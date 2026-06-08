using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003632 RID: 13874
	internal class EntityCommon
	{
		// Token: 0x060203A7 RID: 132007 RVA: 0x00B2BA40 File Offset: 0x00B29C40
		protected EntityCommon()
		{
		}

		// Token: 0x1700A500 RID: 42240
		// (get) Token: 0x060203A8 RID: 132008 RVA: 0x00B2BA48 File Offset: 0x00B29C48
		public static EntityCommon Instance
		{
			get
			{
				if (EntityCommon.instance == null)
				{
					lock (EntityCommon.sync)
					{
						if (EntityCommon.instance == null)
						{
							EntityCommon.instance = new EntityCommon();
						}
					}
				}
				return EntityCommon.instance;
			}
		}

		// Token: 0x060203A9 RID: 132009 RVA: 0x00B2BAA0 File Offset: 0x00B29CA0
		public IView GetCreatorView(IEntity @this, string constructorName)
		{
			if (constructorName == null)
			{
				throw new ArgumentNullException("constructorName");
			}
			IMethodInstance methodInstance = @this.GetMethodInstances()[constructorName];
			if (methodInstance.MethodInstanceType == MethodInstanceType.Creator)
			{
				return new View(methodInstance);
			}
			if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
			{
				return new View(methodInstance, true);
			}
			throw new MetadataObjectNotFoundException(typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CantGetCreatorView"), new object[] { constructorName, @this.Namespace, @this.Name }), ExceptionHelper.Instance);
		}

		// Token: 0x060203AA RID: 132010 RVA: 0x00B2BB34 File Offset: 0x00B29D34
		public IView GetUpdaterView(IEntity @this, string updaterName)
		{
			if (updaterName == null)
			{
				throw new ArgumentNullException("updaterName");
			}
			return this.GetMethodInstanceView(@this, updaterName, MethodInstanceType.Updater);
		}

		// Token: 0x060203AB RID: 132011 RVA: 0x00B2BB4E File Offset: 0x00B29D4E
		public IView GetFinderView(IEntity @this, string finderName)
		{
			if (finderName == null)
			{
				throw new ArgumentNullException("finderName");
			}
			return this.GetMethodInstanceView(@this, finderName, MethodInstanceType.Finder);
		}

		// Token: 0x060203AC RID: 132012 RVA: 0x00B2BB67 File Offset: 0x00B29D67
		public IView GetSpecificFinderView(IEntity @this, string specificFinderName)
		{
			if (specificFinderName == null)
			{
				throw new ArgumentNullException("specificFinderName");
			}
			return this.GetMethodInstanceView(@this, specificFinderName, MethodInstanceType.SpecificFinder);
		}

		// Token: 0x060203AD RID: 132013 RVA: 0x00B2BB80 File Offset: 0x00B29D80
		public IView GetBulkSpecificFinderView(IEntity @this, string bulkSpecificFinderName)
		{
			if (bulkSpecificFinderName == null)
			{
				throw new ArgumentNullException("bulkSpecificFinderName");
			}
			return this.GetMethodInstanceView(@this, bulkSpecificFinderName, MethodInstanceType.BulkSpecificFinder);
		}

		// Token: 0x060203AE RID: 132014 RVA: 0x00B2BB9C File Offset: 0x00B29D9C
		public IView GetAssociationView(IEntity @this, IAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (association.GetDestination().Id != @this.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadAssociation"), new object[] { @this.Name, @this.Id, association.Name, association.Id }), "association");
			}
			return new View(association);
		}

		// Token: 0x060203AF RID: 132015 RVA: 0x00B2BC2A File Offset: 0x00B29E2A
		public IView GetIdentityEnumeratorView(IEntity @this)
		{
			return this.GetMethodInstanceView(@this, MethodInstanceType.IdEnumerator);
		}

		// Token: 0x060203B0 RID: 132016 RVA: 0x00B2BC34 File Offset: 0x00B29E34
		public IView GetBulkIdentityEnumeratorView(IEntity @this)
		{
			return this.GetMethodInstanceView(@this, MethodInstanceType.BulkIdEnumerator);
		}

		// Token: 0x060203B1 RID: 132017 RVA: 0x00B2BC3F File Offset: 0x00B29E3F
		public IView GetChangedIdentityEnumeratorView(IEntity @this)
		{
			return this.GetMethodInstanceView(@this, MethodInstanceType.ChangedIdEnumerator);
		}

		// Token: 0x060203B2 RID: 132018 RVA: 0x00B2BC4A File Offset: 0x00B29E4A
		public IView GetDeletedIdentityEnumeratorView(IEntity @this)
		{
			return this.GetMethodInstanceView(@this, MethodInstanceType.DeletedIdEnumerator);
		}

		// Token: 0x060203B3 RID: 132019 RVA: 0x00B2BC55 File Offset: 0x00B29E55
		public IView GetDefaultSpecificFinderView(IEntity @this)
		{
			return new View(this.GetDefaultSpecificFinderMethodInstance(@this));
		}

		// Token: 0x060203B4 RID: 132020 RVA: 0x00B2BC63 File Offset: 0x00B29E63
		public IView GetDefaultBulkSpecificFinderView(IEntity @this)
		{
			return new View(this.GetDefaultBulkSpecificFinderMethodInstance(@this));
		}

		// Token: 0x060203B5 RID: 132021 RVA: 0x00B2BC74 File Offset: 0x00B29E74
		protected virtual IView GetMethodInstanceView(IEntity @this, MethodInstanceType forceType)
		{
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(forceType);
			if (methodInstances.Count == 1)
			{
				return new View(methodInstances[0].Value);
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
			{
				forceType.ToString(),
				@this.Name,
				@this.Namespace
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
			{
				"MethodInstanceType",
				forceType.ToString()
			}), ExceptionHelper.Instance);
		}

		// Token: 0x060203B6 RID: 132022 RVA: 0x00B2BD34 File Offset: 0x00B29F34
		protected virtual IView GetMethodInstanceView(IEntity @this, string methodInstanceName, MethodInstanceType forceType)
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			IMethodInstance methodInstance;
			if (!@this.GetMethodInstances(forceType).TryGetValue(methodInstanceName, out methodInstance))
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CantGetMethodInstanceWithName"), new object[]
				{
					forceType.ToString(),
					methodInstanceName,
					@this.Name,
					@this.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					forceType.ToString()
				}), ExceptionHelper.Instance);
			}
			return new View(methodInstance);
		}

		// Token: 0x060203B7 RID: 132023 RVA: 0x00B2BDFA File Offset: 0x00B29FFA
		public IMethodInstance GetDefaultFinderMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.Finder);
		}

		// Token: 0x060203B8 RID: 132024 RVA: 0x00B2BE04 File Offset: 0x00B2A004
		internal IMethodInstance GetDefaultSpecificFinderMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.SpecificFinder);
		}

		// Token: 0x060203B9 RID: 132025 RVA: 0x00B2BE0E File Offset: 0x00B2A00E
		internal IMethodInstance GetDefaultBulkSpecificFinderMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.BulkSpecificFinder);
		}

		// Token: 0x060203BA RID: 132026 RVA: 0x00B2BE19 File Offset: 0x00B2A019
		internal IMethodInstance GetDefaultAccessCheckerMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.AccessChecker);
		}

		// Token: 0x060203BB RID: 132027 RVA: 0x00B2BE23 File Offset: 0x00B2A023
		internal IMethodInstance GetDefaultSubscriberMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.EventSubscriber);
		}

		// Token: 0x060203BC RID: 132028 RVA: 0x00B2BE2E File Offset: 0x00B2A02E
		internal IMethodInstance GetDefaultUnsubscriberMethodInstance(IEntity @this)
		{
			return this.GetDefaultMethodInstance(@this, MethodInstanceType.EventUnsubscriber);
		}

		// Token: 0x060203BD RID: 132029 RVA: 0x00B2BE3C File Offset: 0x00B2A03C
		protected virtual IMethodInstance GetDefaultMethodInstance(IEntity @this, MethodInstanceType type)
		{
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(type);
			if (methodInstances.Count == 1)
			{
				return methodInstances[0].Value;
			}
			foreach (IMethodInstance methodInstance in methodInstances.Values)
			{
				if (methodInstance.IsDefault)
				{
					return methodInstance;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CannotFindDefaultMethodInstance"), new object[] { type, @this.Name, @this.Namespace }), typeof(IMethodInstance), "Default", ExceptionHelper.Instance);
		}

		// Token: 0x060203BE RID: 132030 RVA: 0x00B2BF10 File Offset: 0x00B2A110
		internal IStreamableFieldDescriptorCollection GetStreamableFields(IDataClass dataClass)
		{
			INamedMethodInstanceDictionary methodInstances = dataClass.GetMethodInstances(MethodInstanceType.StreamAccessor);
			StreamableFieldDescriptorCollection streamableFieldDescriptorCollection = new StreamableFieldDescriptorCollection();
			foreach (IMethodInstance methodInstance in methodInstances.Values)
			{
				StreamableFieldDescriptor streamableFieldDescriptor = new StreamableFieldDescriptor(methodInstance);
				streamableFieldDescriptorCollection.Add(streamableFieldDescriptor);
			}
			return streamableFieldDescriptorCollection;
		}

		// Token: 0x0401A558 RID: 107864
		private static EntityCommon instance;

		// Token: 0x0401A559 RID: 107865
		private static object sync = new object();
	}
}
