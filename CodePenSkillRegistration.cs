// This file registers the CodePenAgent as a skill for orchestration frameworks
// (e.g., Microsoft Bot Framework Orchestrator, Semantic Kernel, or custom LLM agent host)

using System.Threading.Tasks;

namespace CodePenAgentFramework
{
    public static class CodePenSkillRegistration
    {
        // Example registration method (pseudo-code, adapt to your orchestration framework)
        public static void RegisterSkill(/*SkillRegistry registry*/)
        {
            // registry.RegisterFunction("CreatePen", (input) => new CodePenAgent().CreatePenAsync((CreatePenInput)input));
            // registry.RegisterFunction("EmbedPen", (input) => new CodePenAgent().EmbedPen((EmbedPenInput)input));
            // registry.RegisterFunction("OEmbedPen", (input) => new CodePenAgent().OEmbedPenAsync((OEmbedPenInput)input));
            // registry.RegisterFunction("UrlExtensions", (input) => new CodePenAgent().UrlExtensionsAsync((UrlExtensionsInput)input));
        }
    }
}
