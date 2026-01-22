namespace Microsoft.Agents.AI
{
    public interface IAgent
    {
        Task<AgentResult> RunAsync(AgentRequest request, AgentContext context);
    }

    public class AgentRequest
    {
        public string Intent { get; set; } = string.Empty;
        public Dictionary<string, object> Inputs { get; set; } = new();
        public object Input { get; set; } = new();

        public AgentRequest(string intent, Dictionary<string, object> inputs)
        {
            Intent = intent;
            Inputs = inputs;
        }

        public T GetInput<T>(string key)
        {
            return Inputs.ContainsKey(key) ? (T)Inputs[key] : default;
        }
    }

    public class AgentContext
    {
        // Add properties as needed
    }

    public class AgentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, object> Outputs { get; set; } = new();

        public AgentResult() {}
        public AgentResult(bool success)
        {
            Success = success;
        }
        public AgentResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }

    public class FunctionAgent : IAgent
    {
        public FunctionAgent(string name, string description) {}

        public Task<AgentResult> RunAsync(AgentRequest request, AgentContext context)
        {
            // Stub implementation
            return Task.FromResult(new AgentResult());
        }
    }

    // Added WorkflowBuilder stub to resolve missing type errors.
    public class WorkflowBuilder
    {
        public void Build() {}
    }
}