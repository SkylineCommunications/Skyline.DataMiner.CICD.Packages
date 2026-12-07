namespace Assemblers.AutomationTests
{
    using System.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using Skyline.DataMiner.CICD.Parsers.Automation.Xml;
    using Skyline.DataMiner.CICD.Parsers.Common.Xml;

    [TestClass]
    public class ScriptParserTests
    {
        [TestMethod]
        public void ParseScriptMetadata()
        {
            const string xml = @"<DMSScript options=""304"">
    <Name>Script_1</Name>
    <Description>Example script</Description>
    <Type>Automation</Type>
    <Author>SKYLINE2\User</Author>
    <CheckSets>FALSE</CheckSets>
    <Folder>MyFolder</Folder>
    <Interactivity>Always</Interactivity>
    <SolutionId>Solution_1</SolutionId>
    <Credentials>
        <Credential id=""1"">
            <Name>MyCredential</Name>
            <CredentialId>credential-id</CredentialId>
            <Type>Token</Type>
        </Credential>
    </Credentials>
    <Protocols>
        <Protocol id=""2"">
            <Description>My protocol</Description>
            <Name>MyProtocol</Name>
            <Version>1.0.0.0</Version>
            <DefaultElement>200/160</DefaultElement>
        </Protocol>
    </Protocols>
    <Memory>
        <File id=""3"" volatile=""true"">
            <Description>MyMemoryFile</Description>
        </File>
    </Memory>
    <Parameters>
        <ScriptParameter id=""1"" type=""string"" values="""">
            <Description>Reservation ID</Description>
        </ScriptParameter>
    </Parameters>
    <Script>
        <Exe id=""2"" type=""csharp""><Value>[Project:Script_1]</Value></Exe>
    </Script>
</DMSScript>";

            var script = new Script(XmlDocument.Parse(xml));
            var credential = script.ScriptCredentials.Single();
            var memoryFile = script.ScriptMemoryFiles.Single();
            var protocol = script.ScriptProtocols.Single();
            var parameter = script.ScriptParameters.Single();

            Assert.AreEqual("Script_1", script.Name);
            Assert.AreEqual("Example script", script.Description);
            Assert.AreEqual("Automation", script.Type);
            Assert.AreEqual(@"SKYLINE2\User", script.Author);
            Assert.IsFalse(script.CheckSets);
            Assert.AreEqual("MyFolder", script.Folder);
            Assert.AreEqual("Always", script.Interactivity);
            Assert.AreEqual("Solution_1", script.SolutionId);
            Assert.AreEqual(1, credential.Id);
            Assert.AreEqual("MyCredential", credential.Name);
            Assert.AreEqual("credential-id", credential.CredentialId);
            Assert.AreEqual("Token", credential.Type);
            Assert.AreEqual(3, memoryFile.Id);
            Assert.IsTrue(memoryFile.Volatile);
            Assert.AreEqual("MyMemoryFile", memoryFile.Description);
            Assert.AreEqual(2, protocol.Id);
            Assert.AreEqual("My protocol", protocol.Description);
            Assert.AreEqual("MyProtocol", protocol.Name);
            Assert.AreEqual("1.0.0.0", protocol.Version);
            Assert.AreEqual("200/160", protocol.DefaultElement);
            Assert.AreEqual(1, parameter.Id);
            Assert.AreEqual("string", parameter.Type);
            Assert.AreEqual(string.Empty, parameter.Values);
            Assert.AreEqual("Reservation ID", parameter.Description);
        }

        [TestMethod]
        public void ParseScriptWithoutOptionalMetadata()
        {
            const string xml = @"<DMSScript>
    <Name>Script_1</Name>
    <Script />
</DMSScript>";

            var script = new Script(XmlDocument.Parse(xml));

            Assert.IsNull(script.Interactivity);
            Assert.IsNull(script.SolutionId);
        }
    }
}
