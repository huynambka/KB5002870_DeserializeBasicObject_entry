using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHttpFileExtensionThrottleClassifier : SPRequestThrottleClassifier
{
	[Persisted]
	private string m_Extension = string.Empty;

	[Persisted]
	private SPRequestThrottleLevel m_Level = SPRequestThrottleLevel.FirstStage;

	public override SPRequestThrottleLevel ThrottleLevel => m_Level;

	public string Extension => m_Extension;

	public override bool Match(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		return Match(new SPHttpRequest(request));
	}

	internal bool Match(ISPHttpRequest request)
	{
		bool result = false;
		if (request.FilePath != null)
		{
			result = request.FilePath.EndsWith(m_Extension, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	public SPHttpFileExtensionThrottleClassifier()
	{
	}

	public SPHttpFileExtensionThrottleClassifier(string extension, SPRequestThrottleLevel level)
	{
		if (extension == null || !extension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("SPFileExtensionThrottleClassifierConstructErrorMessage"));
		}
		m_Extension = extension;
		m_Level = level;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPHttpFileExtensionThrottleClassifier sPHttpFileExtensionThrottleClassifier))
		{
			return false;
		}
		if (Extension == sPHttpFileExtensionThrottleClassifier.Extension)
		{
			return ThrottleLevel == sPHttpFileExtensionThrottleClassifier.ThrottleLevel;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SPHttpFileExtensionThrottleClassifier\t");
		stringBuilder.Append("File Extension:");
		stringBuilder.Append(Extension);
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}
}
