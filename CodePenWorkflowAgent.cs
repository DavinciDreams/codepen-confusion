using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Agents.AI;

namespace CodePenAgentFramework
{
    // Minimal IAgent implementation for Microsoft Agent Framework (2026)
    public class CodePenWorkflowAgent : IAgent
    {
        public string Id => "codepen-agent";
        public string Name => "CodePen Workflow Agent";
        public string Description => "Agent for CodePen operations (create, embed, oembed, url extensions)";

        // Implement the required message handler for the agent
        private readonly CodePenAgent _agent = new CodePenAgent();

        public async Task<AgentResult> RunAsync(AgentRequest request, AgentContext context, CancellationToken cancellationToken = default)
        {
            if (request.Input is CreatePenInput createPen)
            {
                var result = await _agent.CreatePenAsync(createPen);
                return new AgentResult(result);
            }
            if (request.Input is EmbedPenInput embedPen)
            {
                var result = _agent.EmbedPen(embedPen);
                return new AgentResult(result);
            }
            if (request.Input is OEmbedPenInput oembedPen)
            {
                var result = await _agent.OEmbedPenAsync(oembedPen);
                return new AgentResult(result);
            }
            if (request.Input is UrlExtensionsInput urlExt)
            {
                var result = await _agent.UrlExtensionsAsync(urlExt);
                return new AgentResult(result);
            }
            return new AgentResult($"Unknown input: {request.Input}");
        }

        public Task<AgentResult> RunAsync(AgentRequest request, AgentContext context)
        {
            // Stub implementation
            return Task.FromResult(new AgentResult());
        }
    }
}
