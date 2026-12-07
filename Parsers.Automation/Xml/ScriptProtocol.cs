namespace Skyline.DataMiner.CICD.Parsers.Automation.Xml
{
    using System;

    using Skyline.DataMiner.CICD.Parsers.Common.Xml;

    /// <summary>
    /// Represents a dummy protocol variable of an Automation script.
    /// </summary>
    public class ScriptProtocol
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptProtocol"/> class.
        /// </summary>
        /// <param name="node">The node that represents the protocol.</param>
        public ScriptProtocol(XmlElement node)
        {
            Node = node;
            Id = Convert.ToInt32(node.GetAttributeValue("id"));
            Description = node.Element["Description"]?.InnerText?.Trim();
            Name = node.Element["Name"]?.InnerText?.Trim();
            Version = node.Element["Version"]?.InnerText?.Trim();
            DefaultElement = node.Element["DefaultElement"]?.InnerText?.Trim();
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
        /// Gets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; }

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>The version.</value>
        public string Version { get; }

        /// <summary>
        /// Gets the default element.
        /// </summary>
        /// <value>The default element.</value>
        public string DefaultElement { get; }
    }
}
