using System;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.Dsp;

[AttributeUsage(AttributeTargets.Method)]
[Obsolete("Use the Lists web service instead.")]
internal sealed class ValidationExtensionAttribute : SoapExtensionAttribute
{
	private int m_iPriority;

	[Obsolete("Use the Lists web service instead.")]
	public override Type ExtensionType => typeof(ValidationExtension);

	[Obsolete("Use the Lists web service instead.")]
	public override int Priority
	{
		get
		{
			return m_iPriority;
		}
		set
		{
			m_iPriority = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal ValidationExtensionAttribute()
	{
	}
}
