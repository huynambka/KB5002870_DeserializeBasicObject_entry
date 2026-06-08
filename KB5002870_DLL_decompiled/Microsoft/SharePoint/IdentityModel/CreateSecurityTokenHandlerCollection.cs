using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal delegate IEnumerable<SecurityTokenHandler> CreateSecurityTokenHandlerCollection();
