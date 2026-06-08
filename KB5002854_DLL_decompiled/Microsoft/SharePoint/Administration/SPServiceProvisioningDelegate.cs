using System;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration;

internal delegate void SPServiceProvisioningDelegate(SPServiceApplicationProvisioningTask provisioningTask, SPServiceApplication serviceApplication, WindowsIdentity identity, Guid correlationId);
