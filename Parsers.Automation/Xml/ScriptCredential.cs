namespace Skyline.DataMiner.CICD.Parsers.Automation.Xml
{
    using System;

    using Skyline.DataMiner.CICD.Parsers.Common.Xml;

    /// <summary>
    /// Represents credentials linked to an Automation script.
    /// </summary>
    public class ScriptCredential
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptCredential"/> class.
        /// </summary>
        /// <param name="node">The node that represents the credentials.</param>
        public ScriptCredential(XmlElement node)
        {
            Node = node;
            Id = Convert.ToInt32(node.GetAttributeValue("id"));
            Name = node.Element["Name"]?.InnerText?.Trim();
            CredentialId = node.Element["CredentialId"]?.InnerText?.Trim();
            Type = node.Element["Type"]?.InnerText?.Trim();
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
        /// Gets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; }

        /// <summary>
        /// Gets the credential ID.
        /// </summary>
        /// <value>The credential ID.</value>
        public string CredentialId { get; }

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <value>The type.</value>
        public string Type { get; }
    }
}
