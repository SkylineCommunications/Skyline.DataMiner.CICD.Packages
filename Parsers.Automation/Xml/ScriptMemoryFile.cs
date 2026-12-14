namespace Skyline.DataMiner.CICD.Parsers.Automation.Xml
{
    using System;

    using Skyline.DataMiner.CICD.Parsers.Common.Xml;

    /// <summary>
    /// Represents a memory file of an Automation script.
    /// </summary>
    public class ScriptMemoryFile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptMemoryFile"/> class.
        /// </summary>
        /// <param name="node">The node that represents the memory file.</param>
        public ScriptMemoryFile(XmlElement node)
        {
            Node = node;
            Id = Convert.ToInt32(node.GetAttributeValue("id"));
            Volatile = Boolean.TryParse(node.GetAttributeValue("volatile"), out bool isVolatile) && isVolatile;
            Description = node.Element["Description"]?.InnerText?.Trim();
        }

        /// <summary>
        /// Gets the node.
        /// </summary>
        /// <value>The node.</value>
        public XmlElement Node { get; }

        /// <summary>
        /// Gets the ID.
        /// </summary>
        /// <value>The ID.</value>
        public int Id { get; }

        /// <summary>
        /// Gets a value indicating whether the memory file is volatile.
        /// </summary>
        /// <value><c>true</c> if the memory file is volatile; otherwise, <c>false</c>.</value>
        public bool Volatile { get; }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; }
    }
}
