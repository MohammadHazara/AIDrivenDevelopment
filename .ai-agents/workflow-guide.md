# AI Agent Workflow Guide

## Overview

This directory contains specialized AI agent prompts designed to work with GitHub Copilot for developing the Meeting Room Booking System API. Each agent has a specific role in the development lifecycle.

## The Four Agents

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   Architect  │────>│  Developer   │────>│   Reviewer   │────>│Documentation │
│    Agent     │     │    Agent     │     │    Agent     │     │    Agent     │
│              │     │              │     │              │     │              │
│  Planning &  │     │Code Implement│     │Code Review & │     │  Technical   │
│Architecture  │     │    ation     │     │   Quality    │     │     Docs     │
└──────────────┘     └──────────────┘     └──────────────┘     └──────────────┘
```

### 1. Architect Agent
**Purpose**: Create detailed implementation plans
**File**: `01-architect-agent.md`
**Output**: Implementation plan in `outputs/plans/`

### 2. Developer Agent
**Purpose**: Implement features based on plans
**File**: `02-developer-agent.md`
**Output**: Code files + progress tracking in `outputs/implementations/`

### 3. Reviewer Agent
**Purpose**: Review code quality and identify issues
**File**: `03-reviewer-agent.md`
**Output**: Code review report in `outputs/reviews/`

### 4. Documentation Agent
**Purpose**: Create comprehensive documentation
**File**: `04-documentation-agent.md`
**Output**: Documentation files in `outputs/documentation/` and `docs/`

## How to Use with GitHub Copilot

### Method 1: Explicit Agent Loading (Recommended)

Start your conversation with Copilot by explicitly loading an agent:

```
"Act as the Architect Agent following the instructions in 
.ai-agents/01-architect-agent.md. Create an implementation plan 
for user authentication feature."
```

### Method 2: Sequential Workflow

Follow this conversation flow:

**Step 1 - Planning:**
```
User: "Load architect agent and create implementation plan for booking notifications"
Copilot: [Reads .ai-agents/01-architect-agent.md and creates plan]
```

**Step 2 - Implementation:**
```
User: "Switch to developer agent and implement the plan from outputs/plans/booking-notifications-plan.md"
Copilot: [Reads .ai-agents/02-developer-agent.md and implements]
```

**Step 3 - Review:**
```
User: "Switch to reviewer agent and review the booking notifications implementation"
Copilot: [Reads .ai-agents/03-reviewer-agent.md and reviews]
```

**Step 4 - Documentation:**
```
User: "Switch to documentation agent and document the booking notifications feature"
Copilot: [Reads .ai-agents/04-documentation-agent.md and documents]
```

### Method 3: Direct Context

For quick tasks, provide context directly:

```
User: "Following the developer agent guidelines, implement the CreateBookingCommand"
Copilot: [Implements following coding standards from agent file]
```

## Example: Complete Feature Development

### Feature: Email Notifications for Bookings

#### 1. Architect Agent Phase

**User:**
```
Load the architect agent and create an implementation plan for 
email notifications when bookings are created, updated, or cancelled.
```

**Expected Output:**
- File created: `.ai-agents/outputs/plans/booking-notifications-plan.md`
- Contains: Architecture decisions, implementation steps, dependencies

#### 2. Developer Agent Phase

**User:**
```
Switch to developer agent. Read the plan at 
.ai-agents/outputs/plans/booking-notifications-plan.md and implement it.
```

**Expected Output:**
- Files created/modified in Domain, Application, Infrastructure, API layers
- Progress tracked in: `.ai-agents/outputs/implementations/booking-notifications-progress.md`
- Code follows Clean Architecture and SOLID principles

#### 3. Reviewer Agent Phase

**User:**
```
Switch to reviewer agent and review the booking notifications implementation.
Check for security, performance, and code quality issues.
```

**Expected Output:**
- Review report: `.ai-agents/outputs/reviews/booking-notifications-review.md`
- Issues categorized by severity
- Approval status with recommendations

#### 4. Documentation Agent Phase

**User:**
```
Switch to documentation agent and create complete documentation for 
booking notifications feature.
```

**Expected Output:**
- API docs: `docs/api/booking-notifications-api.md`
- Architecture docs: `docs/architecture/booking-notifications-architecture.md`
- User guide: `docs/guides/booking-notifications-guide.md`
- Updates to: `docs/API.md`, `CHANGELOG.md`, `README.md`

## Directory Structure

```
.ai-agents/
├── 01-architect-agent.md       # Planning agent prompt
├── 02-developer-agent.md       # Development agent prompt
├── 03-reviewer-agent.md        # Review agent prompt
├── 04-documentation-agent.md   # Documentation agent prompt
├── workflow-guide.md           # This file
├── outputs/
│   ├── plans/                  # Implementation plans
│   │   ├── feature1-plan.md
│   │   └── feature2-plan.md
│   ├── implementations/        # Progress tracking
│   │   ├── feature1-progress.md
│   │   └── feature2-progress.md
│   ├── reviews/                # Code reviews
│   │   ├── feature1-review.md
│   │   └── feature2-review.md
│   └── documentation/          # Documentation index
│       ├── feature1-docs.md
│       └── feature2-docs.md
└── templates/
    ├── implementation-plan-template.md
    ├── code-review-template.md
    └── documentation-template.md
```

## Agent Handoff Protocol

Each agent should clearly signal when to move to the next agent:

### From Architect to Developer
```
✅ Implementation plan ready at .ai-agents/outputs/plans/[feature]-plan.md

Ready to proceed with implementation. 
Say: "Switch to Developer Agent and implement the plan"
```

### From Developer to Reviewer
```
✅ Implementation complete for [Feature]
Files Modified: X files
Build Status: ✅ Success

Ready for code review. 
Say: "Switch to Reviewer Agent and review the implementation"
```

### From Reviewer to Documentation
```
✅ Code review complete for [Feature]
Status: Approved
Issues Found: X Critical, Y Important, Z Minor

Ready for documentation. 
Say: "Switch to Documentation Agent and document the feature"
```

### Documentation Complete
```
✅ Documentation complete for [Feature]

Files Created:
- API Documentation: docs/api/[feature]-api.md
- Architecture Doc: docs/architecture/[feature]-architecture.md

Feature is now fully documented and ready for release! 🎉
```

## Best Practices

### 1. Always Start with Architect Agent
Don't skip the planning phase. A good plan saves time in implementation.

### 2. Follow the Order
The workflow is designed to flow: Plan → Implement → Review → Document

### 3. Save Outputs
Keep all agent outputs for reference and audit trail.

### 4. Iterative Refinement
If the reviewer finds issues, go back to developer agent to fix them.

### 5. Update Documentation
Always update documentation when making changes.

### 6. Context Files
Each agent references the project's architecture guidelines in `.github/copilot-instructions.md`

## Advanced Usage

### Parallel Development
Multiple features can be in different stages:

```
Feature A: Documentation Agent (Final stage)
Feature B: Reviewer Agent (Review in progress)
Feature C: Developer Agent (Implementation)
Feature D: Architect Agent (Planning)
```

### Bug Fixes
For bugs, you might skip the architect agent:

```
User: "Switch to developer agent and fix the bug in BookingRepository 
where concurrent bookings aren't properly handled"
```

### Refactoring
Use reviewer agent to identify refactoring opportunities:

```
User: "Act as reviewer agent and analyze the Booking entity for 
potential refactoring opportunities"
```

### Documentation Updates
Use documentation agent standalone:

```
User: "Act as documentation agent and update the API docs to reflect 
the new authentication flow"
```

## Integration with Development Tools

### With GitHub
- Commit after each agent phase
- Use branch naming: `feature/[feature-name]`
- Tag commits with agent phase: `[Architect]`, `[Developer]`, `[Review]`, `[Docs]`

### With CI/CD
- Architect: Creates plan (no CI needed)
- Developer: Triggers build and unit tests
- Reviewer: Runs code quality tools
- Documentation: Builds documentation site

### With Project Management
- Architect output → Link to planning ticket
- Developer output → Link to implementation ticket
- Reviewer output → Link to review ticket
- Documentation output → Link to documentation ticket

## Troubleshooting

### Agent Not Following Instructions
**Problem**: Copilot isn't following agent guidelines

**Solution**: Be more explicit:
```
"You must strictly follow the instructions in .ai-agents/01-architect-agent.md. 
Read that file first, then create the plan."
```

### Context Loss
**Problem**: Copilot forgets previous agent context

**Solution**: Reload the agent:
```
"Reload the developer agent from .ai-agents/02-developer-agent.md and 
continue implementing from where we left off"
```

### Incomplete Output
**Problem**: Agent doesn't complete all sections

**Solution**: Request specific sections:
```
"Complete the 'Testing Strategy' section of the implementation plan 
following the architect agent template"
```

## Metrics and Success Criteria

Track these metrics to measure agent effectiveness:

- **Planning Accuracy**: % of plans that don't require major revisions
- **Implementation Quality**: Code review approval rate
- **Documentation Completeness**: All required sections present
- **Time to Market**: Total time from planning to documented feature

## Customization

You can customize agent prompts by:

1. Editing the agent markdown files
2. Adding project-specific guidelines
3. Including team coding standards
4. Adding company-specific patterns

## Getting Help

If you're unsure which agent to use:

```
User: "I want to add a new feature for recurring bookings. 
Which agent should I use and what steps should I follow?"

Copilot: [Provides guidance on workflow]
```

## Summary

The multi-agent workflow ensures:
- ✅ **Quality**: Each phase has focused expertise
- ✅ **Consistency**: Standardized approach across features
- ✅ **Completeness**: Nothing falls through the cracks
- ✅ **Traceability**: Clear audit trail from plan to docs
- ✅ **Efficiency**: Specialized agents work faster

Start with "Load architect agent and plan [feature name]" and let the workflow guide you!
