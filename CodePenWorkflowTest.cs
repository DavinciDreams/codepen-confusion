using System;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Xunit;

namespace CodePenAgentFramework.Tests
{
    public class CodePenWorkflowTest
    {
        [Fact]
        public async Task TestCreateAndEmbedComponentAsync()
        {
            // Arrange
            var workflow = new CodePenWorkflow();
            var createInput = new CreatePenInput { /* Initialize with test data */ };
            var embedInput = new EmbedPenInput { /* Initialize with test data */ };
            var request = new AgentRequest
            {
                Intent = "CreateAndEmbedComponent",
                Inputs = new { CreatePenInput = createInput, EmbedPenInput = embedInput }
            };
            var context = new AgentContext();

            // Act
            var result = await workflow.HandleAsync(request, context);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Outputs["PrefillUrl"]);
            Assert.NotNull(result.Outputs["EmbedCode"]);
        }

        [Fact]
        public async Task TestAnalyzeAndModifyPenAsync()
        {
            // Arrange
            var workflow = new CodePenWorkflow();
            var codeInput = new UrlExtensionsInput { /* Initialize with test data */ };
            var newPenInput = new CreatePenInput { /* Initialize with test data */ };
            var request = new AgentRequest
            {
                Intent = "AnalyzeAndModifyPen",
                Inputs = new { UrlExtensionsInput = codeInput, CreatePenInput = newPenInput }
            };
            var context = new AgentContext();

            // Act
            var result = await workflow.HandleAsync(request, context);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Outputs["NewPenUrl"]);
        }
    }
}