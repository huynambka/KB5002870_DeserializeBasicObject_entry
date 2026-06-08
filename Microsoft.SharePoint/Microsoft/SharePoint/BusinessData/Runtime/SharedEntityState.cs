using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371F RID: 14111
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class SharedEntityState : MarshalByRefObject, ISharedEntityState
	{
		// Token: 0x06020A68 RID: 133736 RVA: 0x00B56F4C File Offset: 0x00B5514C
		internal SharedEntityState(IEntity targetEntity, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
		{
			if (targetEntity == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SharedEntityState_cs0"), "targetEntity");
			}
			if (methodInstance == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SharedEntityState_cs1"), "methodInstance");
			}
			this.targetEntity = targetEntity;
			this.methodInstance = methodInstance;
			ITypeDescriptor typeDescriptor = methodInstance.GetReturnTypeDescriptor();
			if (typeDescriptor.IsCollection && !typeDescriptor.IsLeaf())
			{
				typeDescriptor = typeDescriptor.GetChildTypeDescriptors()[0];
			}
			this.rootTypeDescriptor = typeDescriptor;
			this.rootTypeDescriptorParameter = this.rootTypeDescriptor.GetParameter();
			this.lobSystem = targetEntity.GetLobSystem();
			this.lobSystemInstance = lobSystemInstance;
			this.sharedDotNotationCache = new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>();
			INamedPropertyDictionary properties = this.rootTypeDescriptor.GetProperties();
			if (properties.ContainsKey("ComplexFormatting"))
			{
				this.SetupComplexFormatting();
				this.complexFormattingEnabled = true;
			}
		}

		// Token: 0x1700A64B RID: 42571
		// (get) Token: 0x06020A69 RID: 133737 RVA: 0x00B57027 File Offset: 0x00B55227
		internal IMethodInstance MethodInstance
		{
			get
			{
				return this.methodInstance;
			}
		}

		// Token: 0x1700A64C RID: 42572
		// (get) Token: 0x06020A6A RID: 133738 RVA: 0x00B5702F File Offset: 0x00B5522F
		public IEntity TargetEntity
		{
			get
			{
				return this.targetEntity;
			}
		}

		// Token: 0x1700A64D RID: 42573
		// (get) Token: 0x06020A6B RID: 133739 RVA: 0x00B57037 File Offset: 0x00B55237
		public ITypeDescriptor RootTypeDescriptor
		{
			get
			{
				return this.rootTypeDescriptor;
			}
		}

		// Token: 0x1700A64E RID: 42574
		// (get) Token: 0x06020A6C RID: 133740 RVA: 0x00B5703F File Offset: 0x00B5523F
		public IParameter RootTypeDescriptorParameter
		{
			get
			{
				return this.rootTypeDescriptorParameter;
			}
		}

		// Token: 0x1700A64F RID: 42575
		// (get) Token: 0x06020A6D RID: 133741 RVA: 0x00B57047 File Offset: 0x00B55247
		public IDictionary<string, ITypeDescriptorCollection> MemberTypeDescriptorDictionary
		{
			get
			{
				return this.typeDescriptors;
			}
		}

		// Token: 0x1700A650 RID: 42576
		// (get) Token: 0x06020A6E RID: 133742 RVA: 0x00B5704F File Offset: 0x00B5524F
		public IDictionary<string, object> MemberRendererDictionary
		{
			get
			{
				return this.renderers;
			}
		}

		// Token: 0x1700A651 RID: 42577
		// (get) Token: 0x06020A6F RID: 133743 RVA: 0x00B57057 File Offset: 0x00B55257
		public ITypeDescriptorCollection ChildTypeDescriptors
		{
			get
			{
				if (this.childTypeDescriptors == null)
				{
					this.childTypeDescriptors = this.RootTypeDescriptor.GetChildTypeDescriptors();
				}
				return this.childTypeDescriptors;
			}
		}

		// Token: 0x1700A652 RID: 42578
		// (get) Token: 0x06020A70 RID: 133744 RVA: 0x00B57078 File Offset: 0x00B55278
		public ILobSystem LobSystem
		{
			get
			{
				return this.lobSystem;
			}
		}

		// Token: 0x1700A653 RID: 42579
		// (get) Token: 0x06020A71 RID: 133745 RVA: 0x00B57080 File Offset: 0x00B55280
		public ILobSystemInstance LobSystemInstance
		{
			get
			{
				return this.lobSystemInstance;
			}
		}

		// Token: 0x1700A654 RID: 42580
		// (get) Token: 0x06020A72 RID: 133746 RVA: 0x00B57088 File Offset: 0x00B55288
		public DataTable DataTableForm
		{
			get
			{
				if (this.entityInstanceTableFormat == null)
				{
					this.entityInstanceTableFormat = this.CreatePrototypeAdoDataTable(this.complexFormattingEnabled);
				}
				return this.entityInstanceTableFormat;
			}
		}

		// Token: 0x1700A655 RID: 42581
		// (get) Token: 0x06020A73 RID: 133747 RVA: 0x00B570AC File Offset: 0x00B552AC
		public IEnumerator<ITypeDescriptor> TargetEntityIdentifierTypeDescriptors
		{
			get
			{
				if (this.targetEntityIdentifierTypeDescriptors == null)
				{
					this.targetEntityIdentifierTypeDescriptors = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
					ITypeDescriptorCollection typeDescriptorsWithIdentifiers = ((ITypeDescriptorInternal)this.rootTypeDescriptor).GetTypeDescriptorsWithIdentifiers();
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						if (typeDescriptor.GetIdentifier().GetEntity().Id == this.targetEntity.Id)
						{
							this.targetEntityIdentifierTypeDescriptors.Add(typeDescriptor);
						}
					}
				}
				return this.targetEntityIdentifierTypeDescriptors.GetEnumerator();
			}
		}

		// Token: 0x1700A656 RID: 42582
		// (get) Token: 0x06020A74 RID: 133748 RVA: 0x00B57148 File Offset: 0x00B55348
		internal IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> DotNotationParserCache
		{
			get
			{
				return this.sharedDotNotationCache;
			}
		}

		// Token: 0x06020A75 RID: 133749 RVA: 0x00B57150 File Offset: 0x00B55350
		private DataTable CreatePrototypeAdoDataTable(bool complexFormatting)
		{
			DataTable dataTable = new DataTable(this.TargetEntity.Name);
			dataTable.Locale = CultureInfo.InvariantCulture;
			ITypeDescriptorCollection typeDescriptorCollection = this.ChildTypeDescriptors;
			foreach (ITypeDescriptor typeDescriptor in typeDescriptorCollection)
			{
				INamedPropertyDictionary properties = typeDescriptor.GetProperties();
				Type type;
				if (complexFormatting && (properties.ContainsKey("FormatString") || properties.ContainsKey("RendererDefinition")))
				{
					type = typeof(string);
				}
				else
				{
					type = this.rootTypeDescriptorParameter.TypeReflector.GetDotNetType(typeDescriptor);
				}
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type = type.GetGenericArguments()[0];
				}
				DataColumn dataColumn = new DataColumn(typeDescriptor.Name, type);
				if (typeDescriptor.ContainsLocalizedDisplayName())
				{
					dataColumn.Caption = typeDescriptor.GetLocalizedDisplayName();
				}
				else
				{
					dataColumn.Caption = typeDescriptor.GetDefaultDisplayName();
				}
				dataTable.Columns.Add(dataColumn);
			}
			return dataTable;
		}

		// Token: 0x06020A76 RID: 133750 RVA: 0x00B57270 File Offset: 0x00B55470
		private void SetupComplexFormatting()
		{
			this.typeDescriptors = new Dictionary<string, ITypeDescriptorCollection>(this.ChildTypeDescriptors.Count);
			this.renderers = new Dictionary<string, object>(this.ChildTypeDescriptors.Count);
		}

		// Token: 0x1700A657 RID: 42583
		// (get) Token: 0x06020A77 RID: 133751 RVA: 0x00B5729E File Offset: 0x00B5549E
		internal bool IsComplexFormattingEnabled
		{
			get
			{
				return this.complexFormattingEnabled;
			}
		}

		// Token: 0x06020A78 RID: 133752 RVA: 0x00B572A8 File Offset: 0x00B554A8
		internal void GetFormatter(ITypeDescriptor fieldTypeDescriptor, string dottedPath, out object renderer, out ITypeDescriptorCollection fieldSubPartDescriptors)
		{
			if (!this.complexFormattingEnabled)
			{
				renderer = null;
				fieldSubPartDescriptors = null;
				return;
			}
			if (this.renderers.TryGetValue(dottedPath, out renderer))
			{
				this.typeDescriptors.TryGetValue(dottedPath, out fieldSubPartDescriptors);
				return;
			}
			ITypeDescriptorInternal typeDescriptorInternal = fieldTypeDescriptor as ITypeDescriptorInternal;
			fieldSubPartDescriptors = typeDescriptorInternal.GetLeaves();
			this.typeDescriptors[dottedPath] = fieldSubPartDescriptors;
			INamedPropertyDictionary properties = fieldTypeDescriptor.GetProperties();
			if (!properties.ContainsKey("FormatString"))
			{
				if (properties.ContainsKey("RendererDefinition"))
				{
					if (properties["RendererDefinition"] is string)
					{
						try
						{
							string text = (string)properties["RendererDefinition"];
							string[] array = text.Split(new char[] { '!' });
							if (array.Length != 2)
							{
								array = new string[] { "", text };
							}
							Type type = Type.GetType(array[1].Trim(), true);
							MethodInfo method = type.GetMethod(array[0].Trim(), BindingFlags.Static | BindingFlags.Public);
							this.renderers[dottedPath] = method;
							renderer = method;
							return;
						}
						catch (Exception ex)
						{
							throw new InvalidMetadataPropertyException(null, ex, "RendererDefinition", dottedPath, typeof(ITypeDescriptor), ExceptionHelper.Instance);
						}
					}
					throw new InvalidMetadataPropertyException("RendererDefinition", dottedPath, typeof(ITypeDescriptor), ExceptionHelper.Instance);
				}
				this.renderers[dottedPath] = null;
				return;
			}
			if (properties["FormatString"] is string)
			{
				renderer = ((string)properties["FormatString"]).Trim();
				this.renderers[dottedPath] = renderer;
				return;
			}
			throw new InvalidMetadataPropertyException("FormatString", dottedPath, typeof(ITypeDescriptor), ExceptionHelper.Instance);
		}

		// Token: 0x0401A9F8 RID: 109048
		private IEntity targetEntity;

		// Token: 0x0401A9F9 RID: 109049
		private ITypeDescriptor rootTypeDescriptor;

		// Token: 0x0401A9FA RID: 109050
		private IParameter rootTypeDescriptorParameter;

		// Token: 0x0401A9FB RID: 109051
		private ITypeDescriptorCollection childTypeDescriptors;

		// Token: 0x0401A9FC RID: 109052
		private ILobSystem lobSystem;

		// Token: 0x0401A9FD RID: 109053
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401A9FE RID: 109054
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection targetEntityIdentifierTypeDescriptors;

		// Token: 0x0401A9FF RID: 109055
		private DataTable entityInstanceTableFormat;

		// Token: 0x0401AA00 RID: 109056
		private IDictionary<string, ITypeDescriptorCollection> typeDescriptors;

		// Token: 0x0401AA01 RID: 109057
		private IDictionary<string, object> renderers;

		// Token: 0x0401AA02 RID: 109058
		private bool complexFormattingEnabled;

		// Token: 0x0401AA03 RID: 109059
		private IMethodInstance methodInstance;

		// Token: 0x0401AA04 RID: 109060
		private IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> sharedDotNotationCache;
	}
}
