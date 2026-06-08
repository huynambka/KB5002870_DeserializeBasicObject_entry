using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Globals : TopologyObjectBase
{
	internal static readonly Guid DefaultId = new Guid("{14B00C34-3F09-441F-AF5D-6BBE3AB5E630}");

	private SPWebService m_SPWebService;

	internal Guid DefaultSmtpServiceId => Guid.Empty;

	public SmtpService DefaultSmtpService
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	internal int DefaultMailCodePage => 0;

	public Encoding DefaultMailEncoding
	{
		get
		{
			Encoding uTF = Encoding.UTF8;
			try
			{
				return Encoding.GetEncoding(0);
			}
			catch (Exception)
			{
				return Encoding.UTF8;
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			IsDirty = true;
		}
	}

	public string DefaultFromAddress
	{
		get
		{
			return null;
		}
		set
		{
			base.IsDirty = true;
		}
	}

	public string DefaultReplyToAddress
	{
		get
		{
			return null;
		}
		set
		{
			base.IsDirty = true;
		}
	}

	protected internal Globals(TopologyManager topologyManager)
		: base(topologyManager)
	{
		SPFarm farm = base.Farm;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		m_SPWebService = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SPWebService>(string.Empty);
		Initialize((SPPersistedObject)(object)m_SPWebService);
	}
}
