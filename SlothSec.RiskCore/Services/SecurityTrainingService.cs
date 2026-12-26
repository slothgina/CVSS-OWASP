namespace SlothSec.RiskCore.Services;

using System.Collections.Generic;
using System.Linq;
using SlothSec.RiskCore.Models;

public class SecurityTrainingService
{
    public IReadOnlyList<MetricLesson> GetAllLessons() =>
    [
        // --- OWASP AIVSS v1.0 Agentic AI Metrics ---
        new MetricLesson(
            Code: "AIVSS: LC",
            Name: "Language-Mediated Control",
            Summary: "Measures whether untrusted natural language (prompts, documents, web pages) can steer the agent's control flow or tool execution.",
            RealWorldExample: "An LLM summarizing an external email follows hidden instructions inside the body to forward sensitive threads.",
            Mitigations:
            [
                "Separate untrusted data from system instructions using structured delimiters or dual-LLM spot-checking.",
                "Enforce deterministic schema validation on tool arguments before execution.",
                "Require human-in-the-loop approval for state-changing or external actions triggered by untrusted text."
            ]
        ),
        new MetricLesson(
            Code: "AIVSS: CP",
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
            Code: "AIVSS: AP",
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
            Code: "AIVSS: RH",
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
            Code: "AIVSS: ES",
            Name: "Extension Binding Surface",
            Summary: "Measures the exposure and privilege level of plugins, MCP servers, APIs, and local tools bound to the agent.",
            RealWorldExample: "An agent connected to an unauthenticated MCP filesystem or SQL server executes arbitrary queries.",
            Mitigations:
            [
                "Restrict MCP servers and plugins to narrow, read-only scopes wherever possible.",
                "Pin trusted tool manifests and block dynamic registration of unverified third-party extensions.",
                "Run code-execution and browser tools inside ephemeral, network-isolated sandboxes."
            ]
        ),

        // --- CVSS v4.0 Core Concepts ---
        new MetricLesson(
            Code: "CVSS 4.0: Exploitability",
            Name: "AV, AC, AT, PR, and UI",
            Summary: "Measures how easily an attacker reaches the vulnerable component, whether preconditions (AT) or privileges (PR) are needed, and if user interaction (UI: None, Passive, Active) is required.",
            RealWorldExample: "An unauthenticated API endpoint exposed to the internet (AV:N/AC:L/AT:N/PR:N/UI:N) allows immediate automated exploitation.",
            Mitigations:
            [
                "Reduce network exposure (AV) using private subnets, zero-trust gateways, and WAF rules.",
                "Enforce strong authentication and least-privilege RBAC to eliminate PR:N exposure.",
                "Eliminate race conditions and fragile configurations that allow low-complexity (AC:L) exploits."
            ]
        ),
        new MetricLesson(
            Code: "CVSS 4.0: Impact",
            Name: "Vulnerable (VC/VI/VA) vs. Subsequent Systems (SC/SI/SA)",
            Summary: "CVSS v4.0 separates direct impact on the vulnerable component from downstream blast radius on connected systems.",
            RealWorldExample: "Compromising a single microservice (VC:H/VI:H) that holds shared cloud IAM keys cascades into full database takeover (SC:H/SI:H).",
            Mitigations:
            [
                "Segment workloads and isolate credentials so a single service compromise cannot pivot laterally (SC/SI/SA).",
                "Encrypt sensitive data at rest and in transit to limit confidentiality loss (VC/SC).",
                "Implement rate limiting, circuit breakers, and automated backups to protect availability (VA/SA)."
            ]
        ),

        // --- OWASP Risk Rating Methodology ---
        new MetricLesson(
            Code: "OWASP: Likelihood",
            Name: "Threat Agent & Vulnerability Factors (0-9)",
            Summary: "Combines attacker capability (Skill, Motive, Opportunity, Size) with technical discoverability and exploitability.",
            RealWorldExample: "A publicly known vulnerability with automated exploit scripts (Ease of Exploit: 9) and zero logging (Intrusion Detection: 9) pushes Likelihood to High.",
            Mitigations:
            [
                "Deploy centralized SIEM alerting and anomaly detection to lower Intrusion Detection risk.",
                "Automate dependency scanning and patch management to shrink the window of exploitability.",
                "Harden public attack surfaces and disable unused endpoints."
            ]
        ),
        new MetricLesson(
            Code: "OWASP: Impact",
            Name: "Technical vs. Business Impact (0-9)",
            Summary: "Balances CIA triad + accountability loss against real-world financial, reputational, compliance (GDPR/HIPAA), and privacy consequences.",
            RealWorldExample: "Even a minor data leak (Technical Impact: Medium) can trigger severe regulatory fines if PII is exposed (Privacy Violation: 9 -> Overall High/Critical).",
            Mitigations:
            [
                "Classify PII and regulated data early and enforce data minimization and tokenization.",
                "Maintain tamper-evident audit logs to preserve accountability.",
                "Align remediation SLAs with the highest business impact band rather than technical severity alone."
            ]
        ),

        // --- Threat Intelligence / AbuseIP Reputation ---
        new MetricLesson(
            Code: "Threat Intel: AbuseIP",
            Name: "IP Confidence Scores & SOC Triage",
            Summary: "Evaluates community-reported malicious activity (0-100% Abuse Confidence Score), total report volume, usage type (Data Center vs. ISP), and whitelisted status.",
            RealWorldExample: "An IP from a hosting provider (Data Center/Web Hosting) with a 95% confidence score and 400+ reports is actively brute-forcing login endpoints, whereas a 15% score on a shared residential ISP or CDN may be a false positive.",
            Mitigations:
            [
                "Block or geo-restrict high-confidence (>75%) non-whitelisted data center IPs at the WAF or firewall edge.",
                "Apply rate-limiting and CAPTCHA challenges rather than hard blocks for low/medium scores or shared mobile/ISP ranges.",
                "Always check authentication logs for successful logins from flagged IPs and revoke active sessions immediately if a breach occurred."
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
        ),
        new TrainingScenario(
            Id: "standard-web",
            Title: "Classic Stored XSS with Session Hijacking",
            Category: "CVSS v4.0 / Traditional Web AppSec",
            Description: "An unsanitized profile field stores malicious JavaScript that executes in an administrator's browser (UI:P) and steals session tokens affecting downstream admin portals (SC:L/SI:L).",
            CombinedVector: "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:P/VC:L/VI:L/VA:N/SC:L/SI:L/SA:N/AIVSS:1.0/LC:N/CP:N/AP:N/RH:N/ES:N",
            WhyItEscalates: "All AIVSS metrics remain None (A0), so severity is driven purely by CVSS v4.0 base exploitability and subsequent system impact.",
            ActionableFixes:
            [
                "Apply context-aware HTML output encoding and sanitize rich-text inputs.",
                "Set HttpOnly, Secure, and SameSite flags on session cookies.",
                "Enforce a strict Content-Security-Policy (CSP) header."
            ]
        )
    ];

    public IReadOnlyList<string> GetDynamicRemediation(AivssMetrics metrics)
    {
        var lessons = GetAllLessons().ToDictionary(l => l.Code);
        var recommendations = new List<string>();

        void Check(string code, AivssMetricLevel level)
        {
            if (level is AivssMetricLevel.H or AivssMetricLevel.L && lessons.TryGetValue($"AIVSS: {code}", out var lesson))
                recommendations.Add($"[{lesson.Name} ({level})]: {lesson.Mitigations[0]}");
        }

        Check("LC", metrics.LC);
        Check("CP", metrics.CP);
        Check("AP", metrics.AP);
        Check("RH", metrics.RH);
        Check("ES", metrics.ES);

        if (recommendations.Count == 0)
            recommendations.Add("Standard Web/AppSec Scope (A0): Prioritize patching, input validation, least-privilege IAM, and network segmentation per CVSS v4.0 base metrics.");

        return recommendations;
    }

    public IReadOnlyList<string> GetOwaspRemediation(OwaspRiskResult result)
    {
        var tips = new List<string>();

        if (result.LikelihoodLevel == RiskSeverity.High)
            tips.Add("[High Likelihood]: Harden public attack surfaces, enforce MFA/RBAC, and enable SIEM alerting to improve intrusion detection.");
        else if (result.LikelihoodLevel == RiskSeverity.Medium)
            tips.Add("[Medium Likelihood]: Review patch SLAs, restrict unnecessary network exposure, and verify logging coverage.");

        if (result.BusinessImpactScore >= 6.0)
            tips.Add("[High Business Impact]: Encrypt sensitive PII, enforce strict access auditing, and escalate remediation priority to match compliance/reputation risk.");

        if (result.TechnicalImpactScore >= 6.0)
            tips.Add("[High Technical Impact]: Isolate affected services, validate all inputs/outputs, and verify backup integrity.");

        if (tips.Count == 0)
            tips.Add("[Low/Note Overall Risk]: Document the finding in your risk register and monitor during routine maintenance cycles.");

        return tips;
    }
}
