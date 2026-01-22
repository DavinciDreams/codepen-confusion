using System.Threading.Tasks;
using Microsoft.Agents.AI;

namespace CodePenAgentFramework
{
    // This class exposes CodePen operations as a FunctionAgent for orchestration
    public class CodePenFunctionAgent : FunctionAgent
    {
        private readonly CodePenAgent _agent = new CodePenAgent();

        public CodePenFunctionAgent() : base("CodePenAgent", "Agent for CodePen operations (create, embed, oembed, url extensions)")
        {
            // Register each function as an agent operation
            RegisterFunction("CreatePen", async (input, context) =>
            {
                var model = input.To<CreatePenInput>();
                var result = await _agent.CreatePenAsync(model);
                return result;
            });

            RegisterFunction("EmbedPen", (input, context) =>
            {
                var model = input.To<EmbedPenInput>();
                var result = _agent.EmbedPen(model);
                return Task.FromResult(result);
            });

            RegisterFunction("OEmbedPen", async (input, context) =>
            {
                var model = input.To<OEmbedPenInput>();
                var result = await _agent.OEmbedPenAsync(model);
                return result;
            });

            RegisterFunction("UrlExtensions", async (input, context) =>
            {
                var model = input.To<UrlExtensionsInput>();
                var result = await _agent.UrlExtensionsAsync(model);
                return result;
            });
        }

        public static void RegisterFunction(string name, Action<string, object> function)
        {
            // Placeholder for function registration logic
        }
    }
}
