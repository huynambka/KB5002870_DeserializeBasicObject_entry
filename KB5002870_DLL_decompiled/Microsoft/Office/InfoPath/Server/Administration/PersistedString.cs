using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("543DD7B9-6E48-438d-86D8-200000000001")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Obsolete]
internal sealed class PersistedString : SPPersistedObject
{
	[Persisted]
	private string _convertedBase64;

	internal string Data
	{
		get
		{
			return _convertedBase64;
		}
		set
		{
			_convertedBase64 = value;
		}
	}

	public PersistedString()
	{
		ULS.SendTraceTag(1832007539u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "PersistedString loaded");
	}

	public override void Update()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		ULS.SendTraceTag(1832007541u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "PersistedString.Update: {0}", ((SPPersistedObject)this).Name);
		((SPPersistedObject)this).Update();
	}

	internal PersistedString(string version, FormTemplate parent, string data)
		: base(FormTemplate.NormalizeTemplateName(((SPPersistedObject)parent).Name + "-" + version), (SPPersistedObject)(object)parent)
	{
		ULS.SendTraceTag(1832007542u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "PersistedString for {0} created with {1} characters", ((SPPersistedObject)parent).Name + "-" + version, data.Length);
		_convertedBase64 = data;
	}
}
