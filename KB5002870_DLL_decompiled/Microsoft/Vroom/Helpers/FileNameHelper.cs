using System;
using System.Collections.Generic;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal class FileNameHelper
{
	private static readonly Dictionary<string, string> InvalidItemNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "forms", "Name is reserved for list forms folder." } };

	internal static string GetLastSegment(ISPResourcePath path)
	{
		string decodedUrl = path.DecodedUrl;
		if (!string.IsNullOrEmpty(decodedUrl))
		{
			int num = decodedUrl.LastIndexOf('/') + 1;
			if (num > 0)
			{
				return decodedUrl.Substring(num);
			}
		}
		return string.Empty;
	}

	internal static string GetValidFileName(string name, ISPWeb web)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)name, "name");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		if (!ValidateFileName(name, web, throwOnError: false))
		{
			name = SPUtility.GetRenamedServerFilename(name, true);
		}
		ValidateFileName(name, web);
		return name;
	}

	internal static bool ValidateFileName(string name, ISPWeb web, bool throwOnError = true, bool encoded = true)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)name, "name");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
		{
			if (throwOnError)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "A valid name must be provided.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25744714u));
			}
			return false;
		}
		if (char.IsWhiteSpace(name[0]) || char.IsWhiteSpace(name[name.Length - 1]))
		{
			if (throwOnError)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided name cannot contain leading, or trailing, spaces.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25744715u));
			}
			return false;
		}
		if (InvalidItemNames.TryGetValue(name, out var value))
		{
			ULS.SendTraceTag(25744716u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, value);
			if (throwOnError)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, value)).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25744717u));
			}
			return false;
		}
		bool isPoundPercentLegalInStorePath = web.IsPoundPercentLegalInStorePath;
		if (!isPoundPercentLegalInStorePath && SPUtility.NeedsServerFileRename(name, encoded))
		{
			if (throwOnError)
			{
				throw FluentExtensions.ExposeMessageToPublic<OrganizationPolicyEnforcedVroomException>(new OrganizationPolicyEnforcedVroomException((ErrorType)0, "Your organization's policy prevents the use of '#' and '%' in filenames. Please contact your administrator")).ID<OrganizationPolicyEnforcedVroomException>(TaggingUtilities.ReserveTag(25744719u));
			}
			return false;
		}
		int num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(name, isPoundPercentLegalInStorePath);
		if (num < 0 && name.StartsWith("/", StringComparison.Ordinal))
		{
			num = 0;
		}
		if (num >= 0)
		{
			ULS.SendTraceTag(25744720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Found invalid characters: name={0}.", new object[1] { name });
			if (throwOnError)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided name contains invalid character '" + name[num] + "'.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25744721u));
			}
			return false;
		}
		return true;
	}
}
