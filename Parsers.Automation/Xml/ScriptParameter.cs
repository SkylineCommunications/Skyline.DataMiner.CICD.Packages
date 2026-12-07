namespace Skyline.DataMiner.CICD.Parsers.Automation.Xml
{
    using System;

    using Skyline.DataMiner.CICD.Parsers.Common.Xml;

    /// <summary>
    /// Represents a script parameter of an Automation script.
    /// </summary>
    public class ScriptParameter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptParameter"/> class.
        /// </summary>
        /// <param name="node">The node that represents the script parameter.</param>
        public ScriptParameter(XmlElement node)
        {
            Node = node;
            Id = Convert.ToInt32(node.GetAttributeValue("id"));
            Type = node.GetAttributeValue("type");
            Values = node.GetAttributeValue("values");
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
        /// Gets the type.
        /// </summary>
        /// <value>The type.</value>
        public string Type { get; }

        /// <summary>
        /// Gets the values.
        /// </summary>
        /// <value>The values.</value>
        public string Values { get; }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; }
    }
}
