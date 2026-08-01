// REGISTRY DOCS — delete this block when done ─────────────────────────────────
// The XML doc comment (///) directly above the method is extracted at publish
// time and shown in the Axiom registry as this node's description.

using Axiom;
using imports.axiom_official.mutation_demo_messages;
using System.Collections.Generic;

namespace Nodes;

public static class AddNodeNode
{
    /// <summary>
    /// TODO: replace with your description — this XML summary is extracted at
    /// publish time and shown in the Axiom registry as this node's documentation.
    ///
    /// <para><c>ax</c> is the AxiomContext (ADR-001): every platform capability is
    /// reached through it — <c>ax.Log()</c>, <c>ax.Secrets()</c>, <c>ax.Agent()</c>,
    /// <c>ax.Reflection()</c>, <c>ax.Mutation()</c>. Node code never talks to the
    /// platform directly.</para>
    /// </summary>
    /// <param name="ax">The AxiomContext: logging, secrets, agent memory, reflection, mutation.</param>
    /// <param name="input">The decoded Pulse for this invocation.</param>
    public static Pulse AddNode(IAxiomContext ax, Pulse input)
    {
        // ADR-051/054: splice axiom-official/identity-demo's Identity into the
        // running graph and wire this node → it. The worker forks a child
        // execution that runs the spliced node to completion (L3.9/L3.10).
        int newIid = ax.Mutation().Flow().AddNode("axiom-official/identity-demo", "0.1.0", "Identity", null);
        int current = ax.Reflection().Flow().Position().CurrentInstance;
        ax.Mutation().Flow().AddEdge(current, newIid, null);
        return new Pulse { Text = input.Text };
    }
}
