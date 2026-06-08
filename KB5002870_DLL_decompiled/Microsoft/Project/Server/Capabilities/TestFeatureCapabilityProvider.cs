using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Project.Server.Capabilities;

internal abstract class TestFeatureCapabilityProvider : IProjectServerCapabilityProvider
{
	internal const string RegKeySubKeyName = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

	ProjectServerCapability IProjectServerCapabilityProvider.Capability => new ProjectServerCapability(GetCapabilityName(), GetCapabilityId());

	protected internal abstract string GetCapabilityName();

	protected internal abstract Guid GetCapabilityId();

	protected internal abstract string GetKeyValue();

	bool IProjectServerCapabilityProvider.IsCapabilityEnabled(IPlatformContext context)
	{
		try
		{
			Guid iD = context.Site.ID;
			string keyValue = GetKeyValue();
			if (keyValue == null)
			{
				return false;
			}
			string[] source = keyValue.Split(';');
			IEnumerable<Guid> source2 = source.Select((string s) => Guid.Parse(s));
			if (source2.Contains(iD))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			string output = $"IsCapabilityEnabled failed with an exception: {ex.GetStringForULS()}";
			ULS.SendTraceTag(4990409u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, output);
			return false;
		}
	}
}
