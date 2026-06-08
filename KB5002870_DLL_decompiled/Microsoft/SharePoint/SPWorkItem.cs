using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkItem
{
	private bool m_bDataInitialized;

	private bool m_bDeleted;

	private uint m_index;

	private object[,] m_arrData;

	private bool[] m_createdProp = new bool[16];

	private bool[] m_updatedProp = new bool[16];

	private DateTime m_deliveryDate;

	private Guid m_type;

	private Guid m_subType;

	private Guid m_id;

	private Guid m_siteId;

	private Guid m_parentId;

	private Guid m_batchId;

	private Guid m_itemGuid;

	private Guid m_webId;

	private DateTime m_created;

	private byte[] m_binaryPayload;

	private string m_textPayload;

	private object m_hydratedPayload;

	private SPWorkItemCollection m_workItems;

	private Guid m_workItemIdToFetch = Guid.Empty;

	public DateTime DeliveryDate
	{
		get
		{
			if (!m_createdProp[0])
			{
				m_deliveryDate = retrieveSchemaDateTime(SPWorkItemCollection.Schema.DeliveryDate);
			}
			return m_deliveryDate;
		}
		set
		{
			SetUpdated(SPWorkItemCollection.Schema.DeliveryDate);
			m_deliveryDate = value;
		}
	}

	public Guid Type
	{
		get
		{
			if (!m_createdProp[1])
			{
				m_type = retrieveSchemaGuid(SPWorkItemCollection.Schema.Type);
			}
			return m_type;
		}
	}

	public Guid SubType
	{
		get
		{
			if (!m_createdProp[2])
			{
				m_subType = retrieveSchemaGuid(SPWorkItemCollection.Schema.SubType);
			}
			return m_subType;
		}
	}

	public Guid Id
	{
		get
		{
			if (!m_bDataInitialized && m_workItemIdToFetch != Guid.Empty)
			{
				return m_workItemIdToFetch;
			}
			if (!m_createdProp[3])
			{
				m_id = retrieveSchemaGuid(SPWorkItemCollection.Schema.Id);
			}
			return m_id;
		}
	}

	public Guid SiteId
	{
		get
		{
			if (!m_createdProp[4])
			{
				m_siteId = retrieveSchemaGuid(SPWorkItemCollection.Schema.SiteId);
			}
			return m_siteId;
		}
	}

	public Guid ParentId
	{
		get
		{
			if (!m_createdProp[5])
			{
				m_parentId = retrieveSchemaGuid(SPWorkItemCollection.Schema.ParentId);
			}
			return m_parentId;
		}
	}

	public int ItemId => (int)retrieveSchema(SPWorkItemCollection.Schema.ItemId);

	public Guid BatchId
	{
		get
		{
			if (!m_createdProp[7])
			{
				m_batchId = retrieveSchemaGuid(SPWorkItemCollection.Schema.BatchId);
			}
			return m_batchId;
		}
	}

	public Guid ItemGuid
	{
		get
		{
			if (!m_createdProp[8])
			{
				m_itemGuid = retrieveSchemaGuid(SPWorkItemCollection.Schema.ItemGuid);
			}
			return m_itemGuid;
		}
	}

	public Guid WebId
	{
		get
		{
			if (!m_createdProp[9])
			{
				m_webId = retrieveSchemaGuid(SPWorkItemCollection.Schema.WebId);
			}
			return m_webId;
		}
	}

	public int UserId => (int)retrieveSchema(SPWorkItemCollection.Schema.UserId);

	public DateTime Created
	{
		get
		{
			if (!m_createdProp[11])
			{
				m_created = retrieveSchemaDateTime(SPWorkItemCollection.Schema.Created);
			}
			return m_created;
		}
	}

	public byte[] BinaryPayload
	{
		get
		{
			if (!m_createdProp[12])
			{
				m_binaryPayload = retrieveSchema(SPWorkItemCollection.Schema.BinaryPayload) as byte[];
			}
			return m_binaryPayload;
		}
		set
		{
			SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
			m_binaryPayload = value;
		}
	}

	internal int BinaryPayloadSize
	{
		get
		{
			if (BinaryPayload != null)
			{
				return m_binaryPayload.Length;
			}
			return 0;
		}
	}

	public string TextPayload
	{
		get
		{
			if (!m_createdProp[13])
			{
				m_textPayload = (string)retrieveSchema(SPWorkItemCollection.Schema.TextPayload);
			}
			return m_textPayload;
		}
		set
		{
			SetUpdated(SPWorkItemCollection.Schema.TextPayload);
			m_textPayload = value;
		}
	}

	internal object HydratedPayload
	{
		get
		{
			return m_hydratedPayload;
		}
		set
		{
			m_hydratedPayload = value;
		}
	}

	public SPWorkItemStatus InternalState => (SPWorkItemStatus)retrieveSchema(SPWorkItemCollection.Schema.InternalState);

	internal SPWorkItem(SPWorkItemCollection workItems, object[,] arrData, uint index)
	{
		if (workItems == null || arrData == null)
		{
			throw new ArgumentNullException();
		}
		m_arrData = arrData;
		m_index = index;
		m_bDataInitialized = true;
		m_workItems = workItems;
	}

	internal SPWorkItem(SPWorkItemCollection workItems, Guid workItemIdToFetch)
	{
		if (workItems == null || workItemIdToFetch == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		m_workItems = workItems;
		m_workItemIdToFetch = workItemIdToFetch;
	}

	internal void SetUpdated(SPWorkItemCollection.Schema schemaIndex)
	{
		if (!m_bDataInitialized)
		{
			FetchData();
		}
		m_createdProp[(int)schemaIndex] = true;
		m_updatedProp[(int)schemaIndex] = true;
	}

	private Guid retrieveSchemaGuid(SPWorkItemCollection.Schema schemaIndex)
	{
		return SPUtility.ObjectToGuid(retrieveSchema(schemaIndex));
	}

	private DateTime retrieveSchemaDateTime(SPWorkItemCollection.Schema schemaIndex)
	{
		return SPUtility.ObjectToDateTime(retrieveSchema(schemaIndex));
	}

	private object retrieveSchema(SPWorkItemCollection.Schema schemaIndex)
	{
		m_createdProp[(int)schemaIndex] = true;
		if (!m_bDataInitialized)
		{
			FetchData();
		}
		if (m_arrData == null)
		{
			throw new ArgumentNullException();
		}
		if (m_arrData.GetLength(0) <= (uint)schemaIndex)
		{
			return null;
		}
		return m_arrData[(uint)schemaIndex, m_index];
	}

	public void Update()
	{
		try
		{
			UpdateNoCatch();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
		finally
		{
			m_bDataInitialized = false;
		}
	}

	internal void UpdateNoCatch()
	{
		m_workItemIdToFetch = Id;
		DateTime deliveryDate = DateTime.MinValue;
		byte[] binaryPayload = null;
		string textPayload = null;
		if (m_updatedProp[0])
		{
			deliveryDate = DeliveryDate;
		}
		if (m_updatedProp[12])
		{
			binaryPayload = m_binaryPayload;
		}
		if (m_updatedProp[13])
		{
			textPayload = m_textPayload;
		}
		m_workItems.UpdateWorkItemNoCatch(Id, deliveryDate, binaryPayload, textPayload);
		m_bDataInitialized = false;
	}

	internal void Delete()
	{
		m_workItemIdToFetch = Id;
		try
		{
			if (!m_bDeleted)
			{
				m_workItems.DeleteWorkItem(SiteId, Id);
				m_bDeleted = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
		finally
		{
			m_bDataInitialized = false;
		}
	}

	internal void DeleteNoCatch()
	{
		m_workItemIdToFetch = Id;
		try
		{
			if (!m_bDeleted)
			{
				m_workItems.DeleteWorkItemNoCatch(SiteId, Id);
				m_bDeleted = true;
			}
		}
		finally
		{
			m_bDataInitialized = false;
		}
	}

	private void FetchData()
	{
		try
		{
			uint columnCount = 0u;
			uint rowCount = 0u;
			object variantWorkItems = null;
			m_workItems.GetWorkItem(m_workItemIdToFetch, out columnCount, out rowCount, out variantWorkItems);
			if (variantWorkItems == null)
			{
				throw new ArgumentNullException();
			}
			m_arrData = (object[,])variantWorkItems;
			m_index = 0u;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913596785u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
		finally
		{
			m_bDataInitialized = true;
			for (int i = 0; i < 16; i++)
			{
				m_createdProp[i] = false;
				m_updatedProp[i] = false;
			}
		}
	}
}
