# AI Agents for Meeting Room Booking System

This directory contains specialized AI agent prompts optimized for GitHub Copilot to assist with different phases of software development.

## Quick Start

### 1. Planning a New Feature
```
"Load architect agent and create implementation plan for [feature name]"
```

### 2. Implementing the Feature
```
"Switch to developer agent and implement the plan from outputs/plans/[feature]-plan.md"
```

### 3. Reviewing the Code
```
"Switch to reviewer agent and review the [feature] implementation"
```

### 4. Creating Documentation
```
"Switch to documentation agent and document the [feature]"
```

## Agents

| Agent | Purpose | File | Output Location |
|-------|---------|------|----------------|
| 🏗️ **Architect** | Create implementation plans | `01-architect-agent.md` | `outputs/plans/` |
| 💻 **Developer** | Implement features | `02-developer-agent.md` | `outputs/implementations/` |
| 🔍 **Reviewer** | Review code quality | `03-reviewer-agent.md` | `outputs/reviews/` |
| 📚 **Documentation** | Write documentation | `04-documentation-agent.md` | `outputs/documentation/` |

## Workflow

```
Feature Request
      ↓
┌─────────────┐
│  Architect  │ → Implementation Plan
└─────────────┘
      ↓
┌─────────────┐
│  Developer  │ → Code Implementation
└─────────────┘
      ↓
┌─────────────┐
│  Reviewer   │ → Code Review Report
└─────────────┘
      ↓
┌─────────────┐
│Documentation│ → Technical Docs
└─────────────┘
      ↓
  Feature Complete ✅
```

## Directory Structure

```
.ai-agents/
├── README.md                      # This file
├── workflow-guide.md              # Detailed usage guide
├── 01-architect-agent.md          # Planning agent
├── 02-developer-agent.md          # Development agent
├── 03-reviewer-agent.md           # Review agent
├── 04-documentation-agent.md      # Documentation agent
├── outputs/
│   ├── plans/                     # Implementation plans
│   ├── implementations/           # Progress tracking
│   ├── reviews/                   # Code reviews
│   └── documentation/             # Doc indices
└── templates/                     # Reusable templates
```

## Benefits

- ✅ **Consistency**: Standardized approach across all features
- ✅ **Quality**: Each phase has focused expertise
- ✅ **Completeness**: Nothing gets missed
- ✅ **Traceability**: Clear audit trail
- ✅ **Efficiency**: Faster development with structured guidance

## Example Usage

### Complete Feature Development

```
# Step 1: Plan
User: "Load architect agent and plan email notifications for bookings"
→ Creates: outputs/plans/booking-notifications-plan.md

# Step 2: Implement
User: "Switch to developer agent and implement the plan"
→ Creates: Code files + outputs/implementations/booking-notifications-progress.md

# Step 3: Review
User: "Switch to reviewer agent and review the implementation"
→ Creates: outputs/reviews/booking-notifications-review.md

# Step 4: Document
User: "Switch to documentation agent and document the feature"
→ Creates: docs/api/booking-notifications-api.md + updates
```

## Tips

1. **Always start with Architect Agent** - Planning saves time
2. **Follow the sequence** - Plan → Implement → Review → Document
3. **Be specific** - Mention exact feature names
4. **Reference outputs** - Each agent can read previous agent outputs
5. **Iterate** - If reviewer finds issues, go back to developer agent

## Learn More

Read the [Workflow Guide](workflow-guide.md) for detailed instructions and advanced usage patterns.

## Project Context

All agents reference the project architecture guidelines in [../.github/copilot-instructions.md](../.github/copilot-instructions.md)

- **Architecture**: Clean Architecture with DDD
- **Tech Stack**: .NET 9, C# 13, EF Core, MediatR
- **Principles**: SOLID, CQRS, Repository Pattern

---

**Ready to start?** Say: "Load architect agent and plan [your feature name]"
