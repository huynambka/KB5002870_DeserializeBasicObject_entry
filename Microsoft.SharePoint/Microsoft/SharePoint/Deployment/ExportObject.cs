using System;
using System.Collections;
using System.Data;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176D RID: 5997
	internal class ExportObject : DeploymentObject
	{
		// Token: 0x0600F882 RID: 63618 RVA: 0x00611442 File Offset: 0x0060F642
		public ExportObject()
		{
		}

		// Token: 0x0600F883 RID: 63619 RVA: 0x00611451 File Offset: 0x0060F651
		public ExportObject(SPExportObject exportObjectInfo, DeploymentObject parentNode)
		{
			this.m_exportObjectInfo = exportObjectInfo;
			base.ObjectType = (SPObjectType)exportObjectInfo.Type;
			this.m_parentNode = parentNode;
			this.m_dependencies = new ArrayList();
		}

		// Token: 0x17004CC2 RID: 19650
		// (get) Token: 0x0600F884 RID: 63620 RVA: 0x00611485 File Offset: 0x0060F685
		// (set) Token: 0x0600F885 RID: 63621 RVA: 0x0061148D File Offset: 0x0060F68D
		public int Ordinal
		{
			get
			{
				return this.m_ordinal;
			}
			set
			{
				this.m_ordinal = value;
			}
		}

		// Token: 0x17004CC3 RID: 19651
		// (get) Token: 0x0600F886 RID: 63622 RVA: 0x00611496 File Offset: 0x0060F696
		// (set) Token: 0x0600F887 RID: 63623 RVA: 0x0061149E File Offset: 0x0060F69E
		public DataSet DataSet
		{
			get
			{
				return this.m_dataSet;
			}
			set
			{
				this.m_dataSet = value;
			}
		}

		// Token: 0x17004CC4 RID: 19652
		// (get) Token: 0x0600F888 RID: 63624 RVA: 0x006114A7 File Offset: 0x0060F6A7
		// (set) Token: 0x0600F889 RID: 63625 RVA: 0x006114AF File Offset: 0x0060F6AF
		public int DataSetRow
		{
			get
			{
				return this.m_dataSetRow;
			}
			set
			{
				this.m_dataSetRow = value;
			}
		}

		// Token: 0x17004CC5 RID: 19653
		// (get) Token: 0x0600F88A RID: 63626 RVA: 0x006114B8 File Offset: 0x0060F6B8
		// (set) Token: 0x0600F88B RID: 63627 RVA: 0x006114C0 File Offset: 0x0060F6C0
		public SPExportObject ObjectInfo
		{
			get
			{
				return this.m_exportObjectInfo;
			}
			set
			{
				this.m_exportObjectInfo = value;
			}
		}

		// Token: 0x17004CC6 RID: 19654
		// (get) Token: 0x0600F88C RID: 63628 RVA: 0x006114C9 File Offset: 0x0060F6C9
		// (set) Token: 0x0600F88D RID: 63629 RVA: 0x006114D1 File Offset: 0x0060F6D1
		public ArrayList Dependencies
		{
			get
			{
				return this.m_dependencies;
			}
			set
			{
				this.m_dependencies = value;
				this.m_dependenciesEnumerator = null;
			}
		}

		// Token: 0x17004CC7 RID: 19655
		// (get) Token: 0x0600F88E RID: 63630 RVA: 0x006114E1 File Offset: 0x0060F6E1
		public IEnumerator DependenciesEnumerator
		{
			get
			{
				if (this.m_dependenciesEnumerator == null)
				{
					this.m_dependenciesEnumerator = this.m_dependencies.GetEnumerator();
				}
				return this.m_dependenciesEnumerator;
			}
		}

		// Token: 0x17004CC8 RID: 19656
		// (get) Token: 0x0600F88F RID: 63631 RVA: 0x00611502 File Offset: 0x0060F702
		// (set) Token: 0x0600F890 RID: 63632 RVA: 0x0061150A File Offset: 0x0060F70A
		public object Children
		{
			get
			{
				return this.m_children;
			}
			set
			{
				this.m_children = value;
			}
		}

		// Token: 0x17004CC9 RID: 19657
		// (get) Token: 0x0600F891 RID: 63633 RVA: 0x00611513 File Offset: 0x0060F713
		// (set) Token: 0x0600F892 RID: 63634 RVA: 0x0061151B File Offset: 0x0060F71B
		public int CurrentChildIndex
		{
			get
			{
				return this.m_currentChildIndex;
			}
			set
			{
				this.m_currentChildIndex = value;
			}
		}

		// Token: 0x17004CCA RID: 19658
		// (get) Token: 0x0600F893 RID: 63635 RVA: 0x00611524 File Offset: 0x0060F724
		// (set) Token: 0x0600F894 RID: 63636 RVA: 0x0061152C File Offset: 0x0060F72C
		public bool DependenciesExported
		{
			get
			{
				return this.m_dependenciesExported;
			}
			set
			{
				this.m_dependenciesExported = value;
			}
		}

		// Token: 0x17004CCB RID: 19659
		// (get) Token: 0x0600F895 RID: 63637 RVA: 0x00611535 File Offset: 0x0060F735
		// (set) Token: 0x0600F896 RID: 63638 RVA: 0x0061153D File Offset: 0x0060F73D
		public bool ObjectDataRetrieved
		{
			get
			{
				return this.m_objectDataRetrieved;
			}
			set
			{
				this.m_objectDataRetrieved = value;
			}
		}

		// Token: 0x17004CCC RID: 19660
		// (get) Token: 0x0600F897 RID: 63639 RVA: 0x00611546 File Offset: 0x0060F746
		public DeploymentObject ParentNode
		{
			get
			{
				return this.m_parentNode;
			}
		}

		// Token: 0x17004CCD RID: 19661
		// (get) Token: 0x0600F898 RID: 63640 RVA: 0x0061154E File Offset: 0x0060F74E
		// (set) Token: 0x0600F899 RID: 63641 RVA: 0x00611556 File Offset: 0x0060F756
		public DateTime EventTime
		{
			get
			{
				return this.m_eventTime;
			}
			set
			{
				this.m_eventTime = value;
			}
		}

		// Token: 0x17004CCE RID: 19662
		// (get) Token: 0x0600F89A RID: 63642 RVA: 0x0061155F File Offset: 0x0060F75F
		// (set) Token: 0x0600F89B RID: 63643 RVA: 0x00611567 File Offset: 0x0060F767
		public long ChangeLogId
		{
			get
			{
				return this.m_changeLogId;
			}
			set
			{
				this.m_changeLogId = value;
			}
		}

		// Token: 0x17004CCF RID: 19663
		// (get) Token: 0x0600F89C RID: 63644 RVA: 0x00611570 File Offset: 0x0060F770
		// (set) Token: 0x0600F89D RID: 63645 RVA: 0x00611578 File Offset: 0x0060F778
		public bool IgnoreForExport
		{
			get
			{
				return this.m_ignoreForExport;
			}
			set
			{
				this.m_ignoreForExport = value;
			}
		}

		// Token: 0x04009A3A RID: 39482
		private const int constDefaultChildrenCollectionSize = 10;

		// Token: 0x04009A3B RID: 39483
		private int m_ordinal;

		// Token: 0x04009A3C RID: 39484
		private DataSet m_dataSet;

		// Token: 0x04009A3D RID: 39485
		private int m_dataSetRow;

		// Token: 0x04009A3E RID: 39486
		private SPExportObject m_exportObjectInfo;

		// Token: 0x04009A3F RID: 39487
		private ArrayList m_dependencies;

		// Token: 0x04009A40 RID: 39488
		private IEnumerator m_dependenciesEnumerator;

		// Token: 0x04009A41 RID: 39489
		private bool m_dependenciesExported;

		// Token: 0x04009A42 RID: 39490
		private object m_children;

		// Token: 0x04009A43 RID: 39491
		private int m_currentChildIndex = -1;

		// Token: 0x04009A44 RID: 39492
		private DeploymentObject m_parentNode;

		// Token: 0x04009A45 RID: 39493
		private bool m_objectDataRetrieved;

		// Token: 0x04009A46 RID: 39494
		private long m_changeLogId;

		// Token: 0x04009A47 RID: 39495
		private DateTime m_eventTime;

		// Token: 0x04009A48 RID: 39496
		private bool m_ignoreForExport;
	}
}
