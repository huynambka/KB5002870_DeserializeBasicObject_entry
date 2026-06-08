using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TopologyObjectBase
{
	private const string SPPropertyBagPortalProperties = "Microsoft.SharePoint.Portal.Properties";

	private const string PropertiesRootProperty = "properties";

	private const string PortalPropertiesRoot = "portal";

	private const string LastModifiedProperty = "LastModified";

	private const string LastModifiedUserProperty = "LastModifiedUser";

	private const string LastModifiedServerProperty = "LastModifiedServer";

	private SPPersistedObject m_PersistedObject;

	private TopologyManager m_TopologyManager;

	private string m_Properties;

	private SmartXmlNode m_PropertiesXml;

	private SmartXmlNode m_PortalPropertiesXml;

	private bool m_IsDirty = true;

	private object m_innerLock = new object();

	protected internal virtual TopologyManager TopologyManager
	{
		get
		{
			return m_TopologyManager;
		}
		set
		{
			m_TopologyManager = value;
			m_IsDirty = true;
		}
	}

	internal SPFarm Farm
	{
		get
		{
			SPFarm result = null;
			if (m_TopologyManager != null)
			{
				result = m_TopologyManager.Farm;
			}
			return result;
		}
	}

	protected virtual SPPersistedObject PersistedObject => m_PersistedObject;

	public virtual Guid ID
	{
		get
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				return Guid.Empty;
			}
			return PersistedObject.Id;
		}
	}

	protected virtual Guid _ID
	{
		get
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				return Guid.Empty;
			}
			return PersistedObject.Id;
		}
		set
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				throw new InvalidOperationException("The PersistedObject property must not be null for this operation.");
			}
			PersistedObject.Id = value;
		}
	}

	public virtual DateTime LastModified
	{
		get
		{
			if ((SPPersistedObject)null != PersistedObject)
			{
				object obj = PersistedObject.Properties["LastModified"];
				if (obj != null)
				{
					return (DateTime)obj;
				}
			}
			return DateTime.MinValue;
		}
	}

	public virtual string LastModifiedUser
	{
		get
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				return null;
			}
			return (string)PersistedObject.Properties["LastModifiedUser"];
		}
	}

	public virtual string LastModifiedServer
	{
		get
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				return null;
			}
			return (string)PersistedObject.Properties["LastModifiedServer"];
		}
	}

	public virtual TopologyStatus Status
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)null == PersistedObject)
			{
				return TopologyStatus.Offline;
			}
			return TopologyManager.ConvertToSPSTopologyStatus(PersistedObject.Status);
		}
		set
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)null == PersistedObject)
			{
				throw new InvalidOperationException("The PersistedObject property must not be null for this operation.");
			}
			PersistedObject.Status = TopologyManager.ConvertToWSSTopologyStatus(value);
			m_IsDirty = true;
		}
	}

	protected virtual byte[] Version
	{
		get
		{
			if ((SPPersistedObject)null == PersistedObject)
			{
				return null;
			}
			return BitConverter.GetBytes(PersistedObject.Version);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	protected virtual bool IsNew
	{
		get
		{
			if (!((SPPersistedObject)null == PersistedObject))
			{
				return Guid.Empty == PersistedObject.Id;
			}
			return true;
		}
	}

	protected virtual bool IsDirty
	{
		get
		{
			return m_IsDirty;
		}
		set
		{
			m_IsDirty = value;
		}
	}

	private string Properties => m_Properties;

	internal SmartXmlNode PropertiesXml
	{
		get
		{
			if (m_PropertiesXml == null)
			{
				lock (m_innerLock)
				{
					if (m_PropertiesXml == null)
					{
						XmlDocument xmlDocument = new XmlDocument();
						if (m_Properties != null && m_Properties.Length != 0)
						{
							try
							{
								using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_Properties));
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							catch
							{
								xmlDocument.RemoveAll();
							}
							if (xmlDocument.DocumentElement != null && "properties" != xmlDocument.DocumentElement.Name)
							{
								xmlDocument.RemoveAll();
							}
						}
						SmartXmlNode smartXmlNode = new SmartXmlNode(xmlDocument);
						m_PropertiesXml = smartXmlNode["properties"];
					}
				}
			}
			return m_PropertiesXml;
		}
	}

	internal SmartXmlNode PortalPropertiesXml
	{
		get
		{
			if (m_PortalPropertiesXml == null)
			{
				lock (m_innerLock)
				{
					if (m_PortalPropertiesXml == null)
					{
						m_PortalPropertiesXml = PropertiesXml["portal"];
					}
				}
			}
			return m_PortalPropertiesXml;
		}
	}

	protected TopologyObjectBase()
	{
	}

	protected TopologyObjectBase(TopologyManager topologyManager)
	{
		if (topologyManager == null)
		{
			throw new ArgumentNullException("topologyManager");
		}
		m_TopologyManager = topologyManager;
	}

	public virtual void Commit(bool force)
	{
		Commit();
	}

	public virtual void Commit()
	{
		//IL_009c: Expected O, but got Unknown
		if ((SPPersistedObject)null == PersistedObject)
		{
			throw new InvalidOperationException("The PersistedObject property must not be null for this operation.");
		}
		if (m_PropertiesXml != null)
		{
			m_Properties = m_PropertiesXml.OuterXml;
			PersistedObject.Properties["Microsoft.SharePoint.Portal.Properties"] = m_Properties;
		}
		else if (PersistedObject.Properties.Contains("Microsoft.SharePoint.Portal.Properties"))
		{
			PersistedObject.Properties.Remove("Microsoft.SharePoint.Portal.Properties");
		}
		try
		{
			PersistedObject.Update();
		}
		catch (InvalidOperationException innerException)
		{
			throw new DeletedConcurrencyException(50002, ID, innerException);
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			SPUpdatedConcurrencyException innerException2 = ex;
			throw new UpdatedConcurrencyException(50003, ID, (Exception)(object)innerException2);
		}
		IsDirty = false;
	}

	internal void Initialize(SPPersistedObject persistedObject)
	{
		if ((SPPersistedObject)null == persistedObject)
		{
			throw new ArgumentNullException("persistedObject");
		}
		m_PersistedObject = persistedObject;
		m_Properties = (string)m_PersistedObject.Properties["Microsoft.SharePoint.Portal.Properties"];
		m_PropertiesXml = null;
		m_PortalPropertiesXml = null;
		IsDirty = false;
	}
}
