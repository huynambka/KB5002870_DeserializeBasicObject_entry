using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141C RID: 5148
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldTypeDefinition
	{
		// Token: 0x0600CEA7 RID: 52903 RVA: 0x00529178 File Offset: 0x00527378
		internal SPFieldTypeDefinition(string typeName, string typeDisplayName, string typeShortDescription, string baseRenderingTypeName, string fieldTypeClass, string fieldEditorUserControl, string propertySchema, int typeInfoFlag)
		{
			this.m_typeName = typeName;
			this.m_typeDisplayName = typeDisplayName;
			this.m_typeShortDescription = typeShortDescription;
			this.m_baseRenderingTypeName = baseRenderingTypeName;
			this.m_fieldTypeClass = fieldTypeClass;
			this.m_fieldEditorUserControl = fieldEditorUserControl;
			this.m_propertySchema = propertySchema;
			this.m_typeInfoFlag = typeInfoFlag;
		}

		// Token: 0x17003E9C RID: 16028
		// (get) Token: 0x0600CEA8 RID: 52904 RVA: 0x005291C8 File Offset: 0x005273C8
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x17003E9D RID: 16029
		// (get) Token: 0x0600CEA9 RID: 52905 RVA: 0x005291D0 File Offset: 0x005273D0
		public string TypeDisplayName
		{
			get
			{
				return this.m_typeDisplayName;
			}
		}

		// Token: 0x17003E9E RID: 16030
		// (get) Token: 0x0600CEAA RID: 52906 RVA: 0x005291D8 File Offset: 0x005273D8
		public string TypeShortDescription
		{
			get
			{
				return this.m_typeShortDescription;
			}
		}

		// Token: 0x17003E9F RID: 16031
		// (get) Token: 0x0600CEAB RID: 52907 RVA: 0x005291E0 File Offset: 0x005273E0
		public string BaseRenderingTypeName
		{
			get
			{
				return this.m_baseRenderingTypeName;
			}
		}

		// Token: 0x17003EA0 RID: 16032
		// (get) Token: 0x0600CEAC RID: 52908 RVA: 0x005291E8 File Offset: 0x005273E8
		public string FieldTypeClass
		{
			get
			{
				return this.m_fieldTypeClass;
			}
		}

		// Token: 0x17003EA1 RID: 16033
		// (get) Token: 0x0600CEAD RID: 52909 RVA: 0x005291F0 File Offset: 0x005273F0
		public string FieldEditorUserControl
		{
			get
			{
				return this.m_fieldEditorUserControl;
			}
		}

		// Token: 0x17003EA2 RID: 16034
		// (get) Token: 0x0600CEAE RID: 52910 RVA: 0x005291F8 File Offset: 0x005273F8
		public string PropertySchema
		{
			get
			{
				return this.m_propertySchema;
			}
		}

		// Token: 0x17003EA3 RID: 16035
		// (get) Token: 0x0600CEAF RID: 52911 RVA: 0x00529200 File Offset: 0x00527400
		public bool Sortable
		{
			get
			{
				return (this.m_typeInfoFlag & 1) != 0;
			}
		}

		// Token: 0x17003EA4 RID: 16036
		// (get) Token: 0x0600CEB0 RID: 52912 RVA: 0x0052920F File Offset: 0x0052740F
		public bool Filterable
		{
			get
			{
				return (this.m_typeInfoFlag & 2) != 0;
			}
		}

		// Token: 0x17003EA5 RID: 16037
		// (get) Token: 0x0600CEB1 RID: 52913 RVA: 0x0052921E File Offset: 0x0052741E
		public bool UserCreatable
		{
			get
			{
				return (this.m_typeInfoFlag & 4) != 0;
			}
		}

		// Token: 0x17003EA6 RID: 16038
		// (get) Token: 0x0600CEB2 RID: 52914 RVA: 0x0052922D File Offset: 0x0052742D
		public bool ShowOnListCreate
		{
			get
			{
				return (this.m_typeInfoFlag & 8) != 0;
			}
		}

		// Token: 0x17003EA7 RID: 16039
		// (get) Token: 0x0600CEB3 RID: 52915 RVA: 0x0052923C File Offset: 0x0052743C
		public bool ShowOnDocumentLibraryCreate
		{
			get
			{
				return (this.m_typeInfoFlag & 16) != 0;
			}
		}

		// Token: 0x17003EA8 RID: 16040
		// (get) Token: 0x0600CEB4 RID: 52916 RVA: 0x0052924C File Offset: 0x0052744C
		public bool ShowOnSurveyCreate
		{
			get
			{
				return (this.m_typeInfoFlag & 32) != 0;
			}
		}

		// Token: 0x17003EA9 RID: 16041
		// (get) Token: 0x0600CEB5 RID: 52917 RVA: 0x0052925C File Offset: 0x0052745C
		public bool ShowOnColumnTemplateCreate
		{
			get
			{
				return (this.m_typeInfoFlag & 64) != 0;
			}
		}

		// Token: 0x17003EAA RID: 16042
		// (get) Token: 0x0600CEB6 RID: 52918 RVA: 0x0052926C File Offset: 0x0052746C
		public bool AllowBaseTypeRendering
		{
			get
			{
				return (this.m_typeInfoFlag & 128) != 0;
			}
		}

		// Token: 0x04008424 RID: 33828
		private string m_typeName;

		// Token: 0x04008425 RID: 33829
		private string m_typeDisplayName;

		// Token: 0x04008426 RID: 33830
		private string m_typeShortDescription;

		// Token: 0x04008427 RID: 33831
		private string m_baseRenderingTypeName;

		// Token: 0x04008428 RID: 33832
		private string m_fieldTypeClass;

		// Token: 0x04008429 RID: 33833
		private string m_fieldEditorUserControl;

		// Token: 0x0400842A RID: 33834
		private string m_propertySchema;

		// Token: 0x0400842B RID: 33835
		private int m_typeInfoFlag;
	}
}
