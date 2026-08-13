# Security Policy

## Supported Versions

Only the latest version on the default branch is supported.

## Reporting a Vulnerability

Do not disclose security vulnerabilities in public issues.

Report vulnerabilities privately through GitHub Security Advisories:

1. Open the repository's **Security** tab.
2. Select **Advisories**.
3. Select **Report a vulnerability**.

Include the following information where possible:

- A description of the issue and its potential impact
- Steps to reproduce the issue
- The affected commit or release
- Expected and actual behavior
- Relevant logs, screenshots, or proof-of-concept code

An initial response will be sent as soon as possible.

## Project Scope

This repository contains potentially harmful code as part of an art project
intended to run in isolated virtual machines. The project intentionally
demonstrates documented destructive and disruptive behavior when the user
explicitly enables it.

The following reports are in scope:

- Unintended behavior that occurs without explicit user consent
- Ways to bypass or undermine the project's safety confirmations
- Behavior that exceeds the risks documented by the project
- Vulnerabilities that create additional security impact beyond the intended
  local demonstration

Documented behavior that is explicitly enabled by the user in an isolated
environment is not considered a vulnerability by itself.

## Abuse Reports

If this project or its release artifacts are being used to target systems
without authorization, report the incident privately through GitHub Security
Advisories. Include relevant URLs, file hashes, logs, and other evidence.

## Coordinated Disclosure

Allow reasonable time for investigation and remediation before public
disclosure. Do not include sensitive information or data obtained from systems
you do not own or have permission to test.
