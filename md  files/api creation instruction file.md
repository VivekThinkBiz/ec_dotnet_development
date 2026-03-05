## Task: Implement APIs in Existing .NET Project Based on Documentation

You are working on an **existing .NET backend project** that already contains several APIs.
Your task is to **implement new APIs based on the provided `.md` documentation files**.
*create new branch and then start to implement below steps.
---

# Project Context

The repository contains:

1. **Existing .NET API project**

   * Contains already implemented APIs.
   * Do **not modify or break existing APIs**.

2. **API Requirement Files**

   * Multiple `.md` files containing full API specifications.
   
3. **Coding Rules Folder**

   * Located inside the project:

     ```
     ai_rules/
     ```
You **must strictly follow these rules while implementing APIs**.

---

# Implementation Requirements

## 1. Read API Documentation

Carefully read each `.md` file and extract:

* Endpoint
* HTTP Method
* Request model
* Response model
* Validation rules
* Business logic

---

## 2. Implement APIs in the Existing Project

While implementing:

* Follow the **existing project architecture**
* Follow all rules inside **`ai_rules`**
* Reuse existing:

  * services
  * repository patterns
  * DTO patterns
  * logging mechanisms

Do **NOT introduce a completely new structure**.

---

## 3. Maintain Compatibility

Ensure:

* Existing APIs remain unchanged
* No breaking changes are introduced
* Project structure remains consistent

---

## 4. Code Quality Requirements

Ensure the implementation includes:

* Proper models
* DTOs
* Controllers
* Services
* Validations
* Error handling
* Logging (if required by rules)

---

## 5. Build and Debug

After implementing APIs:

1. Build the project.
2. If build errors occur:

   * Fix them.
3. If runtime errors occur:

   * Debug and resolve them.

Continue until the project **builds successfully without errors**.

---

## 6. Functional Testing

After successful build:

Test the APIs to ensure:

* Request validation works
* Business logic works correctly
* Response structure matches `.md` documentation

Use:

* Swagger

Fix any issues found.

---

## 7. Final Verification

Before completion ensure:

* APIs match `.md` specifications
* Code follows `ai_rules`
* Project builds successfully
* APIs function correctly

---

# Final Output

After everything is complete, provide:

1. Summary of APIs implemented
2. Files created or modified
3. Endpoints list
4. Example request/response
5. Any assumptions made

Then notify:

**"Implementation completed. Ready for review."**

---

# Important Instructions

* Do **not guess missing details**.
* If any requirement is unclear, **ask for clarification before implementation**.
* Always prioritize **existing project architecture and rules**.
