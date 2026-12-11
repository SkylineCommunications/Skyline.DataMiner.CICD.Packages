namespace Skyline.DataMiner.CICD.Assemblers.Automation
{
    using System;

    using Skyline.DataMiner.CICD.Assemblers.Common;

    /// <summary>
    /// Holds data that the <see cref="AutomationScriptBuilder"/> instances of a single packaging run can share, such as the evaluations of referenced projects.
    /// </summary>
    /// <remarks>
    /// <para>Create one instance per packaging run and assign it to the <see cref="AutomationScriptBuilder.BuildCache"/> of every builder in that run.
    /// Without a shared cache, every builder evaluates all referenced projects again, which gets slow when many scripts reference the same libraries.</para>
    /// <para>Don't reuse an instance across packaging runs: it doesn't detect changes to project files or rebuilt assemblies.</para>
    /// <para>This type is thread-safe.</para>
    /// </remarks>
    public sealed class AutomationScriptBuildCache
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationScriptBuildCache"/> class.
        /// </summary>
        public AutomationScriptBuildCache()
            : this(MSBuildHelpers.EvaluateReferenceProject)
        {
        }

        internal AutomationScriptBuildCache(Func<string, string, string, ReferencedProjectInfo> evaluateReferenceProject)
        {
            ReferenceProjectEvaluations = new ReferenceProjectEvaluationCache(evaluateReferenceProject);
        }

        internal ReferenceProjectEvaluationCache ReferenceProjectEvaluations { get; }
    }
}
