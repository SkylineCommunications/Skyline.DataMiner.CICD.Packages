namespace Skyline.DataMiner.CICD.Assemblers.Automation
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;

    using Skyline.DataMiner.CICD.Assemblers.Common;

    /// <summary>
    /// Thread-safe cache of referenced-project evaluations, so concurrent builders that share it evaluate each project only once.
    /// </summary>
    internal sealed class ReferenceProjectEvaluationCache
    {
        private readonly ConcurrentDictionary<(string Path, string Framework, string Configuration), Lazy<ReferencedProjectInfo>> projects =
            new ConcurrentDictionary<(string Path, string Framework, string Configuration), Lazy<ReferencedProjectInfo>>();
        private readonly Func<string, string, string, ReferencedProjectInfo> evaluate;

        internal ReferenceProjectEvaluationCache()
            : this(MSBuildHelpers.EvaluateReferenceProject)
        {
        }

        internal ReferenceProjectEvaluationCache(Func<string, string, string, ReferencedProjectInfo> evaluate)
        {
            this.evaluate = evaluate;
        }

        internal ReferencedProjectInfo Evaluate(string path, string framework, string configuration)
        {
            return Evaluate(path, framework, configuration, out _);
        }

        /// <param name="path">The project file path.</param>
        /// <param name="framework">The requested target framework.</param>
        /// <param name="configuration">The build configuration.</param>
        /// <param name="cached"><see langword="true"/> when an earlier request already finished evaluating the project, so this call didn't evaluate it or wait for it.</param>
        internal ReferencedProjectInfo Evaluate(string path, string framework, string configuration, out bool cached)
        {
            var key = (Path.GetFullPath(path), framework ?? string.Empty, configuration ?? string.Empty);
            var project = projects.GetOrAdd(key, k => new Lazy<ReferencedProjectInfo>(() => evaluate(k.Path, framework, configuration)));
            cached = project.IsValueCreated;

            try
            {
                return project.Value;
            }
            catch
            {
                // Don't cache failures: a later request evaluates the project again.
                ((ICollection<KeyValuePair<(string Path, string Framework, string Configuration), Lazy<ReferencedProjectInfo>>>)projects)
                    .Remove(new KeyValuePair<(string Path, string Framework, string Configuration), Lazy<ReferencedProjectInfo>>(key, project));
                throw;
            }
        }

        internal void Clear()
        {
            projects.Clear();
        }
    }
}
