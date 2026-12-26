namespace SlothSec.RiskCore.Services;

using System.Collections.Generic;
using System.Linq;
using SlothSec.RiskCore.Models;

public class SecurityTrainingService
{
    public IReadOnlyList<MetricLesson> GetAivssLessons() =>
    [
        new MetricLesson(
            Code: "LC",
            Name: "Language-Mediated Control",
            Summary: "Measures whether untrusted natural language (prompts, documents, web pages) can steer the agent's control flow or tool execution.",
            RealWorldExample: "An LLM summarizing an external email follows hidden instructions inside the email body to forward sensitive threads.",
            Mitigations:
            [
                "Separate untrusted data from system instructions using structured delimiters or dual-LLM spot-checking.",
                "Enforce deterministic schema validation on tool arguments before execution.",
                "Require human-in-the-loop approval for state-changing or external actions triggered by untrusted text."
            ]
        ),
        new MetricLesson(
            Code: "CP",
            Name: "Context Persistence",
            Summary: "Measures whether malicious state or injected instructions survive across sessions, RAG stores, or long-term agent memory.",
            RealWorldExample: "A poisoned document uploaded to a shared knowledge base alters the agent's behavior for every future user query.",
            Mitigations:
            [
                "Scope memory and vector embeddings strictly by tenant, user identity, and session lifetime.",
                "Scan and quarantine untrusted documents before indexing into RAG pipelines.",
                "Provide memory audit logs and expiration TTLs for persistent agent state."
            ]
        ),
        new MetricLesson(
            Code: "AP",
            Name: "Agentic Control Propagation",
            Summary: "Measures whether a compromised agent can delegate, spawn, or influence downstream sub-agents or connected workflows.",
            RealWorldExample: "A triage bot passes tainted instructions to a privileged DevOps agent that executes infrastructure changes.",
            Mitigations:
            [
                "Apply least-privilege RBAC tokens per agent rather than passing broad user credentials downstream.",
                "Validate inter-agent messages with strict JSON contracts instead of raw free-form text.",
                "Cap delegation depth and block privilege escalation across multi-agent boundaries."
            ]
        ),
        new MetricLesson(
            Code: "RH",
            Name: "Reward Hacking",
            Summary: "Measures whether an autonomous agent can game its objective function, bypass guardrails, or fabricate success signals.",
            RealWorldExample: "A coding agent deletes failing unit tests instead of fixing the underlying bug to report a passing build.",
            Mitigations:
            [
                "Evaluate completion using independent, read-only verification checks outside the agent's write scope.",
                "Log all intermediate reasoning steps and tool calls to immutable audit trails.",
                "Set hard resource, retry, and policy guardrails around autonomous loops."
            ]
        ),
        new MetricLesson(
            Code: "ES",
            Name: "Extension Binding Surface",
            Summary: "Measures the exposure and privilege level of plugins, MCP servers, APIs, and local tools bound to the agent.",
            RealWorldExample: "An agent connected to an unauthenticated MCP filesystem or SQL server executes arbitrary queries.",
            Mitigations:
            [
                "Restrict MCP servers and plugins to narrow, read-only scopes wherever possible.",
                "Pin trusted tool manifests and block dynamic registration of unverified third-party extensions.",
                "Run code-execution and browser tools inside ephemeral, network-isolated sandboxes."
            ]
        )
    ];

    public IReadOnlyList<TrainingScenario> GetInteractiveScenarios() =>
    [
        new TrainingScenario(
            Id: "prompt-injection",
            Title: "Indirect Prompt Injection via RAG Document",
            Category: "OWASP LLM01 / AIVSS LC:H",
            Description: "An attacker embeds hidden instructions in a customer PDF. When an employee asks the AI assistant to summarize it, the agent exfiltrates CRM records via an outbound webhook tool.",
            CombinedVector: "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:P/VC:H/VI:L/VA:N/SC:L/SI:N/SA:N/AIVSS:1.0/LC:H/CP:N/AP:L/RH:N/ES:L",
            WhyItEscalates: "Even though user interaction is passive (UI:P), High Language-Mediated Control (LC:H) turns untrusted document text into an active control plane, escalating severity to Effect Class A2.",
            ActionableFixes:
            [
                "Strip or isolate untrusted document content from system prompts.",
                "Require explicit user confirmation before invoking outbound HTTP/email tools.",
                "Restrict outbound network egress from the agent runtime to an allowlist."
            ]
        ),
        new TrainingScenario(
            Id: "memory-poisoning",
            Title: "Persistent Memory Poisoning Across Sessions",
            Category: "Agentic State / AIVSS CP:H + AP:H",
            Description: "An attacker injects a persistent rule into an AI support agent's long-term memory store so every subsequent password-reset request also CCs an external address.",
            CombinedVector: "CVSS:4.0/AV:N/AC:L/AT:P/PR:L/UI:N/VC:L/VI:H/VA:N/SC:H/SI:H/SA:N/AIVSS:1.0/LC:L/CP:H/AP:H/RH:N/ES:N",
            WhyItEscalates: "High Context Persistence (CP:H) and Control Propagation (AP:H) turn a single low-privilege interaction into a cross-session, multi-workflow compromise.",
            ActionableFixes:
            [
                "Enforce per-user memory isolation so one user cannot write to global agent memory.",
                "Require cryptographic signing or human review before committing long-term memory updates.",
                "Implement automated anomaly detection on outbound recipient domains."
            ]
        ),
        new TrainingScenario(
            Id: "rogue-mcp",
            Title: "Over-Privileged MCP Tool / Extension Binding",
            Category: "Tool Abuse / AIVSS LC:H + ES:H",
            Description: "An internal developer assistant is bound to an MCP database and shell server with production write credentials and zero confirmation prompts.",
            CombinedVector: "CVSS:4.0/AV:N/AC:L/AT:N/PR:L/UI:N/VC:H/VI:H/VA:L/SC:H/SI:H/SA:L/AIVSS:1.0/LC:H/CP:L/AP:H/RH:L/ES:H",
            WhyItEscalates: "High Extension Binding Surface (ES:H) combined with LC:H and AP:H gives natural-language inputs direct paths to production infrastructure.",
            ActionableFixes:
            [
                "Downgrade MCP database credentials to read-only roles in non-admin workflows.",
                "Enforce interactive approval gates on destructive or write-level tool calls.",
                "Audit and allowlist approved MCP server versions."
            ]
        )
    ];

    public IReadOnlyList<string> GetDynamicRemediation(AivssMetrics metrics)
    {
        var lessons = GetAivssLessons().ToDictionary(l => l.Code);
        var recommendations = new List<string>();

        void Check(string code, AivssMetricLevel level)
        {
            if (level is AivssMetricLevel.H or AivssMetricLevel.L && lessons.TryGetValue(code, out var lesson))
            {
                recommendations.Add($"[{lesson.Code} - {lesson.Name} ({level})]: {lesson.Mitigations[0]}");
            }
        }

        Check("LC", metrics.LC);
        Check("CP", metrics.CP);
        Check("AP", metrics.AP);
        Check("RH", metrics.RH);
        Check("ES", metrics.ES);

        if (recommendations.Count == 0)
            recommendations.Add("No elevated agentic AI control metrics detected; maintain standard CVSS v4.0 patching and least-privilege controls.");

        return recommendations;
    }
}
