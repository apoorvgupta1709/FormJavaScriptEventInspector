# Form JavaScript & Event Handler Inspector

A diagnostic tool for Microsoft Dataverse and Dynamics 365 forms built for the XrmToolBox ecosystem.

## Overview
This tool parses FormXML definitions to map every client-side event handler (OnLoad, OnSave, OnChange, and TabStateChange) into a single unified grid. It validates JavaScript web resource dependencies, identifies unreferenced functions, detects legacy Xrm.Page references, and analyzes cross-component field dependencies including Business Rules, Plugin Steps, and Workflows.

## Core Capabilities
- **Flat Event Matrix**: Inspect all form event registrations with target attributes, libraries, function names, and execution context settings.
- **Dead Code and Health Analysis**: Cross-reference handler configurations with published JavaScript web resources to identify missing files or missing function definitions.
- **360 Field Dependency Audit**: Review where a specific column is referenced across client scripts, business rules, SDK message processing steps, and workflows.
- **Source Code Viewer**: Inspect retrieved JavaScript files directly within the application.
- **Export Options**: Export audit details to CSV format or standalone HTML reports.

## Prerequisites & Installation
Install via the XrmToolBox Tool Library by searching for `Form JavaScript & Event Handler Inspector` or package via NuGet. Requires .NET Framework 4.8.

## Author & Support
- Author: Apoorv Gupta
- LinkedIn: https://www.linkedin.com/in/apoorv-gupta-298825185/
- GitHub Sponsors: https://github.com/sponsors/apoorvgupta1709
- License: MIT
