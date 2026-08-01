// TESTS — delete this block when done ─────────────────────────────────────────
// Tests are required to publish this package. The publish pipeline runs your
// tests as a quality gate — a package will not be published if tests fail or
// do not meet the minimum requirements.
//
// Requirements checked before publishing:
//   - At least one test per node
//   - All tests must pass
//   - Output fields must be meaningfully asserted — not just null-checked
//
// The generated test below is a starting point. Replace the TODO comment with
// real assertions that verify your node returns correct data for known inputs.
// Think: given a specific input, what should the output fields contain?
//
// Run your tests locally at any time:
//   axiom test

using Axiom;
using imports.axiom_official.mutation_demo_messages;
using System.Collections.Generic;
using Xunit;

namespace Nodes;

public class AddNodeTest
{
    // A no-op AxiomContext a node author edits to drive a specific scenario.
    // Memory returns empty (the test does not connect to the sidecar proxy),
    // reflection exposes an empty graph, mutation is a sink. Implement only what
    // your assertions need.
    private sealed class TestContext : IAxiomContext
    {
        public IAxiomContext.ILogger Log() => new NoopLog();
        public IAxiomContext.ISecrets Secrets() => new NoopSecrets();
        public IAxiomContext.IAgent Agent() => new NoopAgent();
        public string ExecutionId() => "test-execution-id";
        public string FlowId() => "test-flow-id";
        public string TenantId() => "test-tenant-id";
        public IAxiomContext.IReflection Reflection() => new NoopReflection();
        public IAxiomContext.IMutation Mutation() => new NoopMutation();

        private sealed class NoopLog : IAxiomContext.ILogger
        {
            public void Debug(string m, IDictionary<string, string>? a = null) {}
            public void Info(string m, IDictionary<string, string>? a = null) {}
            public void Warn(string m, IDictionary<string, string>? a = null) {}
            public void Error(string m, IDictionary<string, string>? a = null) {}
        }
        private sealed class NoopSecrets : IAxiomContext.ISecrets
        {
            public (string Value, bool Found) Get(string name) => ("", false);
        }
        private sealed class NoopAgent : IAxiomContext.IAgent
        {
            public IAxiomContext.IAgentMemory Memory() => new Mem();
            private sealed class Mem : IAxiomContext.IAgentMemory
            {
                public IAxiomContext.ISessionMemory Session(string id) => new Sess();
                public IReadOnlyList<IAxiomContext.MemoryEntry> Search(string q, int limit) => new List<IAxiomContext.MemoryEntry>();
                public string Write(string content, double importance) => "";
            }
            private sealed class Sess : IAxiomContext.ISessionMemory
            {
                public IReadOnlyList<IAxiomContext.MemoryEntry> Search(string q, int limit) => new List<IAxiomContext.MemoryEntry>();
                public string Write(string content, double importance) => "";
                public IAxiomContext.ISessionHistory History() => new Hist();
                public void End() {}
            }
            private sealed class Hist : IAxiomContext.ISessionHistory
            {
                public IReadOnlyList<IAxiomContext.ConversationTurn> Last(int n) => new List<IAxiomContext.ConversationTurn>();
                public void Append(string role, string content) {}
            }
        }
        private sealed class NoopReflection : IAxiomContext.IReflection
        {
            public IAxiomContext.IFlowReflection Flow() => new NoopFlow();
            private sealed class NoopFlow : IAxiomContext.IFlowReflection
            {
                public IReadOnlyList<IAxiomContext.ReflectionNode> Nodes() => new List<IAxiomContext.ReflectionNode>();
                public IReadOnlyList<IAxiomContext.ReflectionEdge> Edges() => new List<IAxiomContext.ReflectionEdge>();
                public IReadOnlyList<IAxiomContext.ReflectionEdge> LoopEdges() => new List<IAxiomContext.ReflectionEdge>();
                public IAxiomContext.FlowPosition Position() => new IAxiomContext.FlowPosition(0, 0, new Dictionary<int, int>(), new List<string>());
                public string GraphId() => "";
            }
        }
        private sealed class NoopMutation : IAxiomContext.IMutation
        {
            public IAxiomContext.IFlowMutation Flow() => new FlowMut();
            private sealed class FlowMut : IAxiomContext.IFlowMutation
            {
                public int AddNode(string pkg, string ver, string node, IAxiomContext.CanvasPosition? pos) => 0;
                public void AddEdge(int src, int dst, IAxiomContext.EdgeCondition? cond) {}
            }
        }
    }

    [Fact]
    public void TestAddNode()
    {
        IAxiomContext ax = new TestContext();
        var input = new Pulse { Text = "mutate-me" };
        var result = AddNodeNode.AddNode(ax, input);
        // The mock's mutation buffer is a sink (AddNode→0, AddEdge no-op), so the
        // node still returns its echo. Catches the AddNode/AddEdge/Position calls
        // throwing or being wired to the wrong method.
        Assert.Equal("mutate-me", result.Text);
    }
}
