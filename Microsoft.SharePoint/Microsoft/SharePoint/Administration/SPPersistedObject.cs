using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002B2 RID: 690
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[DataContract]
	[Guid("3B60B328-F4D6-4902-BEC6-E904179FA246")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPersistedObject : SPAutoSerializingObject, ICloneable
	{
		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x001E1828 File Offset: 0x001DFA28
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x001E1830 File Offset: 0x001DFA30
		public virtual string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (this.PersistedStoreProvider != null && !this.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Name = value.Trim();
			}
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x001E1884 File Offset: 0x001DFA84
		internal void RenameWithoutValidation(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_Name = value.Trim();
			try
			{
				this.m_SkipPersistedStoreWriteCheck = true;
				this.Update();
			}
			finally
			{
				this.m_SkipPersistedStoreWriteCheck = false;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x001E18D4 File Offset: 0x001DFAD4
		public virtual string TypeName
		{
			get
			{
				return base.GetType().ToString();
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x001E18E1 File Offset: 0x001DFAE1
		public virtual string DisplayName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x001E18E9 File Offset: 0x001DFAE9
		// (set) Token: 0x06002225 RID: 8741 RVA: 0x001E18F4 File Offset: 0x001DFAF4
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				if (this.PersistedStoreProvider != null && !this.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.DependencyIds != null && this.DependencyIds.Count != 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (Guid guid in this.DependencyIds)
					{
						stringBuilder.AppendLine();
						stringBuilder.Append(guid);
					}
					throw new InvalidOperationException(SPResource.GetString("CannotChangeDependencyParentObjectId", new object[]
					{
						this.m_Id,
						stringBuilder.ToString()
					}));
				}
				this.m_Id = value;
				this.m_WasIdUserSet = true;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x001E19DC File Offset: 0x001DFBDC
		internal bool WasIdUserSet
		{
			get
			{
				return this.m_WasIdUserSet;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x001E19E4 File Offset: 0x001DFBE4
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x001E19EC File Offset: 0x001DFBEC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual SPObjectStatus Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				if (this.PersistedStoreProvider != null && !this.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Status = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x001E1A21 File Offset: 0x001DFC21
		public SPPersistedObject Parent
		{
			get
			{
				if (this.PersistedStoreProvider == null)
				{
					return null;
				}
				return this.PersistedStoreProvider.GetParent(this);
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x001E1A39 File Offset: 0x001DFC39
		public long Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x001E1A41 File Offset: 0x001DFC41
		internal void InvalidateRowVersion()
		{
			this.m_Version = (long)SPConstants.InvalidRowVersion;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x001E1A4F File Offset: 0x001DFC4F
		internal void SetVersion(long version)
		{
			this.m_Version = version;
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x001E1A58 File Offset: 0x001DFC58
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x001E1A60 File Offset: 0x001DFC60
		public bool DeploymentLocked
		{
			get
			{
				return this.m_DeploymentLocked;
			}
			set
			{
				ULS.SendTraceTag(4469763U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting DeploymentLockState to {0} for {1}", new object[] { value, this });
				this.m_DeploymentLocked = value;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x001E1AA0 File Offset: 0x001DFCA0
		public Hashtable Properties
		{
			get
			{
				Hashtable hashtable = this.m_Properties;
				if (hashtable == null)
				{
					hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
					this.m_Properties = hashtable;
				}
				return hashtable;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x001E1ACA File Offset: 0x001DFCCA
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x001E1AD2 File Offset: 0x001DFCD2
		internal Guid ParentId
		{
			get
			{
				return this.m_ParentId;
			}
			set
			{
				this.m_ParentId = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x001E1ADB File Offset: 0x001DFCDB
		protected internal bool WasCreated
		{
			get
			{
				return this.m_Version != (long)SPConstants.InvalidRowVersion;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x001E1AEE File Offset: 0x001DFCEE
		internal bool WasDeleted
		{
			get
			{
				return this.m_WasDeleted;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06002234 RID: 8756 RVA: 0x001E1AF6 File Offset: 0x001DFCF6
		internal bool InCoreUpdate
		{
			get
			{
				return this.m_InCoreUpdate;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x001E1AFE File Offset: 0x001DFCFE
		internal List<Guid> DependencyIds
		{
			get
			{
				return this.m_Dependencies;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x001E1B08 File Offset: 0x001DFD08
		internal SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				if (this.PersistedStoreProvider == null)
				{
					ULS.SendTraceTag(8226464U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "PersistedStoreProvider is null,stacktrace is {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium) });
				}
				if (this.PersistedStoreProvider != null)
				{
					return this.PersistedStoreProvider.ConfigurationDatabase;
				}
				return null;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x001E1B5F File Offset: 0x001DFD5F
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x001E1B68 File Offset: 0x001DFD68
		internal ISPPersistedStoreProvider PersistedStoreProvider
		{
			get
			{
				return this.m_PersistedStoreProvider;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(8226465U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "m_PersistedStoreProvider is being set to null. Call stack: {0}", new object[] { Environment.StackTrace });
				}
				this.m_PersistedStoreProvider = value;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x001E1BA5 File Offset: 0x001DFDA5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPFarm Farm
		{
			get
			{
				if (base.GetType() == typeof(SPFarm))
				{
					return (SPFarm)this;
				}
				if (this.PersistedStoreProvider != null)
				{
					return this.PersistedStoreProvider.Farm;
				}
				return null;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x001E1BDC File Offset: 0x001DFDDC
		// (set) Token: 0x0600223B RID: 8763 RVA: 0x001E1C50 File Offset: 0x001DFE50
		internal LastUpdateInfo LastUpdateInfo
		{
			get
			{
				return new LastUpdateInfo
				{
					User = this.m_LastUpdatedUser,
					Process = this.m_LastUpdatedProcess,
					Machine = this.m_LastUpdatedMachine,
					Time = this.m_LastUpdatedTime,
					ThreadId = this.m_LastUpdatedThreadId,
					StackTrace = this.m_LastUpdatedStackTrace,
					CorrelationId = this.m_LastUpdatedCorrelationId
				};
			}
			set
			{
				this.m_LastUpdatedUser = value.User;
				this.m_LastUpdatedProcess = value.Process;
				this.m_LastUpdatedMachine = value.Machine;
				this.m_LastUpdatedTime = value.Time;
				this.m_LastUpdatedThreadId = value.ThreadId;
				this.m_LastUpdatedStackTrace = value.StackTrace;
				this.m_LastUpdatedCorrelationId = value.CorrelationId;
			}
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x001E1CB8 File Offset: 0x001DFEB8
		public SPPersistedObject()
		{
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x001E1D0E File Offset: 0x001DFF0E
		public static bool operator ==(SPPersistedObject a, SPPersistedObject b)
		{
			return object.ReferenceEquals(a, b) || (a != null && b != null && a.Id == b.Id);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x001E1D34 File Offset: 0x001DFF34
		public static bool operator !=(SPPersistedObject a, SPPersistedObject b)
		{
			return !(a == b);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x001E1D40 File Offset: 0x001DFF40
		public override bool Equals(object obj)
		{
			return this == obj as SPPersistedObject;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x001E1D50 File Offset: 0x001DFF50
		public override int GetHashCode()
		{
			return this.Id.GetHashCode();
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x001E1D71 File Offset: 0x001DFF71
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Update()
		{
			this.BaseUpdate();
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x001E1D79 File Offset: 0x001DFF79
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual bool HasAdditionalUpdateAccess()
		{
			return false;
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x001E1D7C File Offset: 0x001DFF7C
		public void LegacyUpdate()
		{
			ULS.SendTraceTag(4469764U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing deployment-time only update lock.  Performing legacy update of the high-level SPPersistedObject {0}.  System performance may be impacted by a configuration cache refresh.  Stack: {1}", new object[]
			{
				this,
				SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium)
			});
			this.BaseUpdateCore(true);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x001E1DC1 File Offset: 0x001DFFC1
		internal void BaseUpdate()
		{
			this.BaseUpdateCore(false);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x001E1DCC File Offset: 0x001DFFCC
		private void BaseUpdateCore(bool legacyUpdate)
		{
			ULS.SendTraceTag(947417466U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Updating SPPersistedObject {0}. Version: {1} Ensure: {2}, SkipObjectCallbackCheck: {3}, HashCode: {4}, Id: {5}, Stack: {6}", new object[]
			{
				this.ToString(),
				this.m_Version,
				this.m_EnsureOnUpdate,
				this.m_SkipObjectCallbackCheck,
				base.GetHashCode(),
				this.Id.ToString(),
				SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
			});
			this.ValidateUpdatePermission(legacyUpdate);
			this.m_InCoreUpdate = true;
			SPPersistedObjectChangeEvent sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Change;
			bool wasCreated = this.WasCreated;
			if (!this.WasCreated)
			{
				ULS.SendTraceTag(946108791U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Creating the SPPersistedObject. Updating object for the first time. {0}", new object[] { this });
				sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Create;
				this.OnPreCreate();
				if (this.m_SkipObjectCallbackCheck)
				{
					SPPersistedUpgradableObject sppersistedUpgradableObject = this as SPPersistedUpgradableObject;
					if (sppersistedUpgradableObject != null)
					{
						sppersistedUpgradableObject.InvalidateCompatibility();
					}
				}
				else
				{
					IUpgradable upgradable = this as IUpgradable;
					if (upgradable != null && !upgradable.NeedsUpgrade)
					{
						upgradable.NeedsUpgrade = false;
					}
				}
			}
			long num = this.PersistedStoreProvider.PutObject(this, this.m_EnsureOnUpdate);
			this.m_Version = num;
			this.PersistedStoreProvider.InvalidateCollectionCache(this.Id, base.GetType(), sppersistedObjectChangeEvent);
			if (!wasCreated)
			{
				this.CallOnPostCreateWithRetries();
			}
			this.m_EnsureOnUpdate = false;
			this.m_InCoreUpdate = false;
			ULS.SendTraceTag(943219560U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exiting SPPersistedObject.Update() for {0}", new object[] { this.ToString() }) });
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x001E1F88 File Offset: 0x001E0188
		private void CallOnPostCreateWithRetries()
		{
			ULS.SendTraceTag(21778965U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling OnPostCreate() for {0}", new object[] { this.ToString() });
			try
			{
				this.RunWithRetries<Exception>(5, delegate
				{
					this.OnPostCreate();
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21778966U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "OnPostCreate() failed for {0}! This function will  never be set again. {1}", new object[]
				{
					this.ToString(),
					ex.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(21778967U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "OnPostCreate() succeeded for {0}", new object[] { this.ToString() });
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x001E2048 File Offset: 0x001E0248
		private void ValidateUpdatePermission(bool legacyUpdate)
		{
			if (!legacyUpdate && this.WasCreated && this.DeploymentLocked)
			{
				throw new InvalidOperationException(SPResource.GetString("PostSetupConfigUpdatesDisallowed", new object[] { this }));
			}
			if (!this.m_SkipPersistedStoreWriteCheck && !this.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this) && !this.HasAdditionalUpdateAccess())
			{
				ULS.SendTraceTag(946108789U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, could not be updated because the current user is not a Farm Administrator.", new object[] { this.ToString() });
				this.PersistedStoreProvider.InvalidateCache(this);
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.m_SkipCanaryValidation)
			{
				this.m_SkipCanaryValidation = false;
			}
			else if (HttpContext.Current != null && HttpContext.Current.Items["FormDigestValidated"] == null)
			{
				ULS.SendTraceTag(943219558U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Validating canary." });
				if (!SPUtility.ValidateFormDigest())
				{
					this.PersistedStoreProvider.InvalidateCache(this);
					throw new SecurityException();
				}
			}
			try
			{
				this.Validate();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946108790U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, could not be updated because validation failed. {1}", new object[]
				{
					this.ToString(),
					ex.Message
				});
				this.PersistedStoreProvider.InvalidateCache(this);
				throw;
			}
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x001E21B4 File Offset: 0x001E03B4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Delete()
		{
			ULS.SendTraceTag(946108792U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Deleting the SPPersistedObject, {0}.", new object[] { this.ToString() });
			this.PersistedStoreProvider.DeleteObject(this);
			this.m_WasDeleted = true;
			this.PersistedStoreProvider.InvalidateCollectionCache(this.Id, base.GetType(), SPPersistedObjectChangeEvent.Delete);
			ULS.SendTraceTag(943219562U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exiting SPPersistedObject.Delete() for {0}", new object[] { this.ToString() }) });
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x001E2254 File Offset: 0x001E0454
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Provision()
		{
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x001E2256 File Offset: 0x001E0456
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Unprovision()
		{
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x001E2258 File Offset: 0x001E0458
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			if (this.m_ToString == null)
			{
				this.m_ToString = this.CreateDiagnosticString();
			}
			return this.m_ToString;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x001E2274 File Offset: 0x001E0474
		internal string CreateDiagnosticString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.GetType().Name);
			if (!string.IsNullOrEmpty(this.Name))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Name={0}", new object[] { this.Name });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x001E22D0 File Offset: 0x001E04D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Uncache()
		{
			this.PersistedStoreProvider.InvalidateCache(this);
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x001E22DE File Offset: 0x001E04DE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public object Clone()
		{
			return this.PersistedStoreProvider.CloneObject(this);
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x001E22EC File Offset: 0x001E04EC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public T GetChild<T>(string name) where T : SPPersistedObject, new()
		{
			return (T)((object)this.PersistedStoreProvider.GetObject(name, this.Id, typeof(T)));
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x001E230F File Offset: 0x001E050F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public T GetChild<T>() where T : SPPersistedObject, new()
		{
			return this.GetChild<T>(string.Empty);
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x001E231C File Offset: 0x001E051C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void RunWithConcurrencyRetries(SPPersistedObject.CodeToRunWithRetries codeToRunWithConcurrencyRetries)
		{
			this.RunWithConcurrencyRetries(5, codeToRunWithConcurrencyRetries);
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x001E2326 File Offset: 0x001E0526
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPPersistedObject(string name, SPPersistedObject parent)
			: this(name, parent, Guid.NewGuid())
		{
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x001E2338 File Offset: 0x001E0538
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPPersistedObject(string name, SPPersistedObject parent, Guid id)
		{
			this.InitializeCore(parent.PersistedStoreProvider, id, parent.Id, name);
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x001E23A4 File Offset: 0x001E05A4
		internal SPPersistedObject(ISPPersistedStoreProvider persistedStoreProvider)
		{
			if (persistedStoreProvider == null)
			{
				persistedStoreProvider = this as ISPPersistedStoreProvider;
			}
			Guid guid = Guid.NewGuid();
			string name = persistedStoreProvider.Name;
			this.InitializeCore(persistedStoreProvider, guid, guid, name);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x001E241C File Offset: 0x001E061C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void Validate()
		{
			if (this.m_WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject", new object[0]));
			}
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x001E243C File Offset: 0x001E063C
		private void RunWithConcurrencyRetries(int maxAttempts, SPPersistedObject.CodeToRunWithRetries codeToRunWithRetries)
		{
			this.RunWithRetries<SPConcurrencyException>(maxAttempts, codeToRunWithRetries);
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x001E2448 File Offset: 0x001E0648
		private void RunWithRetries<T>(int maxAttempts, SPPersistedObject.CodeToRunWithRetries codeToRunWithRetries)
		{
			if (maxAttempts < 2)
			{
				throw new ArgumentOutOfRangeException("maxAttempts");
			}
			int num = 1;
			try
			{
				IL_0011:
				codeToRunWithRetries();
			}
			catch (RuntimeException ex)
			{
				if (ex.InnerException is T && num++ < maxAttempts)
				{
					this.Uncache();
					SPPersistedObject @object = this.Farm.GetObject(this.Id);
					this.Initialize(@object);
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
			catch (Exception ex2)
			{
				if (ex2 is T && num++ < maxAttempts)
				{
					this.Uncache();
					SPPersistedObject object2 = this.Farm.GetObject(this.Id);
					this.Initialize(object2);
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x001E2514 File Offset: 0x001E0714
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Update(bool ensure)
		{
			this.m_EnsureOnUpdate = ensure;
			this.Update();
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x001E2524 File Offset: 0x001E0724
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void UpdateWithNoObjectCallbackCheck()
		{
			this.m_SkipObjectCallbackCheck = true;
			try
			{
				this.Update();
			}
			finally
			{
				this.m_SkipObjectCallbackCheck = false;
			}
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x001E2558 File Offset: 0x001E0758
		internal static SPAutoSerializingObject GetInstance(XmlNode xml, Guid classId, bool bResolveMissingTypes)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			XmlAttribute xmlAttribute = xml.Attributes[SPConstants.SerializedFaultyTypeElement];
			if (xmlAttribute != null && xmlAttribute.Value != null)
			{
				string value = xmlAttribute.Value;
				if (string.CompareOrdinal(value, "True") == 0)
				{
					ULS.SendTraceTag(17342984U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Object of Type:{0} will not be loaded as the type is not known in this machine.", new object[] { classId });
					return null;
				}
			}
			XmlAttribute xmlAttribute2 = xml.Attributes[SPConstants.SerializedFieldType];
			if (xmlAttribute2 == null)
			{
				throw new ArgumentNullException("attr");
			}
			string value2 = xmlAttribute2.Value;
			Type type = SPTypeSerializer.DeserializeType(value2, classId, bResolveMissingTypes);
			if (type != null)
			{
				return SPAutoSerializingObject.GetInstanceFromType(type, value2);
			}
			return null;
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x001E2614 File Offset: 0x001E0814
		internal static SPAutoSerializingObject GetInstance(XElement xml, Guid classId, bool bResolveMissingTypes)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			XAttribute xattribute = xml.Attribute(SPConstants.SerializedFaultyTypeElement);
			if (xattribute != null && xattribute.Value != null)
			{
				string value = xattribute.Value;
				if (string.CompareOrdinal(value, "True") == 0)
				{
					ULS.SendTraceTag(17342985U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Object of Type:{0} will not be loaded as the type is not known in this machine.", new object[] { classId });
					return null;
				}
			}
			XAttribute xattribute2 = xml.Attribute(SPConstants.SerializedFieldType);
			if (xattribute2 == null)
			{
				throw new ArgumentNullException("attr");
			}
			string value2 = xattribute2.Value;
			Type type = SPTypeSerializer.DeserializeType(value2, classId, bResolveMissingTypes);
			if (type != null)
			{
				return SPAutoSerializingObject.GetInstanceFromType(type, value2);
			}
			return null;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x001E26CF File Offset: 0x001E08CF
		internal void Initialize(SPPersistedObject clone)
		{
			this.Initialize(clone.PersistedStoreProvider, clone.Id, clone.ParentId, clone.Name, clone.Status, clone.Version, clone.GetStateXml());
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x001E2704 File Offset: 0x001E0904
		internal static SPPersistedObject CreateFromFile(FileInfo fi, SPPersistedObject parent)
		{
			SPPersistedObject sppersistedObject = null;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					if (!fi.Exists)
					{
						return null;
					}
					using (FileStream fileStream = SPServer.OpenFile(fi, false))
					{
						if (fileStream == null)
						{
							return null;
						}
						using (XmlTextReader xmlTextReader = new XmlTextReader(fileStream))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlTextReader.MoveToContent();
							Guid guid = Guid.NewGuid();
							Guid id = parent.Id;
							Guid guid2 = new Guid(xmlTextReader.GetAttribute("classId"));
							string text = XmlConvert.DecodeName(xmlTextReader.GetAttribute("name"));
							SPObjectStatus spobjectStatus = (SPObjectStatus)int.Parse(xmlTextReader.GetAttribute("status"), NumberFormatInfo.InvariantInfo);
							XmlDocument xmlDocument = new XmlDocument();
							xmlTextReader.Read();
							xmlDocument.Load(xmlTextReader);
							sppersistedObject = (SPPersistedObject)SPPersistedObject.GetInstance(xmlDocument.DocumentElement, guid2, parent.ConfigurationDatabase.AutoResolveMissingTypes);
							if (sppersistedObject != null)
							{
								sppersistedObject.Initialize(parent.ConfigurationDatabase, guid, id, text, spobjectStatus, (long)SPConstants.InvalidRowVersion, xmlDocument);
							}
						}
					}
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(4286153U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex.ToString());
				sppersistedObject = null;
			}
			catch (XmlException ex2)
			{
				ULS.SendTraceTag(4286154U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex2.ToString());
				sppersistedObject = null;
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(4286155U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex3.ToString());
				sppersistedObject = null;
			}
			catch (DirectoryNotFoundException ex4)
			{
				ULS.SendTraceTag(4286156U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex4.ToString());
				sppersistedObject = null;
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(4286157U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex5.ToString());
				sppersistedObject = null;
				throw;
			}
			return sppersistedObject;
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x001E297C File Offset: 0x001E0B7C
		private static Guid GetImportParentId(string scope, SPConfigurationDatabase configDb)
		{
			if (scope != null)
			{
				if (scope == "Farm")
				{
					return configDb.Farm.Id;
				}
				if (scope == "WebService")
				{
					return SPWebService.ContentService.Id;
				}
				if (scope == "WebApplication")
				{
					using (IEnumerator<SPWebApplication> enumerator = SPWebService.ContentService.WebApplications.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							SPWebApplication spwebApplication = enumerator.Current;
							return spwebApplication.Id;
						}
					}
					throw new InvalidOperationException("Web Application scoped features cannot be imported.  No web applications have been created.");
				}
			}
			throw new InvalidOperationException("Unsupported SPPersistedObject Import Scope: " + scope);
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x001E2A34 File Offset: 0x001E0C34
		internal void Initialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version, XmlDocument state)
		{
			try
			{
				this.InitializeCore(persistedStoreProvider, id, parentId, name);
				this.m_Status = status;
				this.m_Version = version;
				this.m_ContainingObject = this;
				SPConfigurationDatabase spconfigurationDatabase = persistedStoreProvider as SPConfigurationDatabase;
				base.SetStateXml(state, spconfigurationDatabase != null && spconfigurationDatabase.AutoResolveMissingTypes);
				if (spconfigurationDatabase != null)
				{
					spconfigurationDatabase.InvalidateNameCache(this);
				}
				try
				{
					this.OnDeserializationWithTrace();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3249866U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} OnDeserialization method failed with the following error.  The method will be called again during the next cache refresh or process restart.:\n{3}", new object[]
					{
						name,
						id,
						parentId,
						ex.ToString()
					}) });
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(926246010U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} failed to initialize with the following error:\n{3}", new object[]
				{
					name,
					id,
					parentId,
					ex2.ToString()
				}) });
				throw;
			}
			this.TraceInitialize(persistedStoreProvider, id, parentId, name, status, version);
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x001E2B90 File Offset: 0x001E0D90
		private void TraceInitialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version)
		{
			try
			{
				ULS.SendTraceTag(6848668U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Refreshed SPPersistedObject with Name {0}, Id {1}, Parent {2}, Version {3}. Last update info: [{4}]", new object[] { name, id, parentId, version, this.LastUpdateInfo }) });
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
				string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6848669U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "SPPersistedObject refresh stack trace: {0}", new object[] { text });
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x001E2C54 File Offset: 0x001E0E54
		internal void Initialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version, XElement state)
		{
			try
			{
				this.InitializeCore(persistedStoreProvider, id, parentId, name);
				this.m_Status = status;
				this.m_Version = version;
				this.m_ContainingObject = this;
				SPConfigurationDatabase spconfigurationDatabase = persistedStoreProvider as SPConfigurationDatabase;
				base.SetStateXmlNew(state.Elements(), false, spconfigurationDatabase != null && spconfigurationDatabase.AutoResolveMissingTypes);
				if (spconfigurationDatabase != null)
				{
					spconfigurationDatabase.InvalidateNameCache(this);
				}
				try
				{
					this.OnDeserializationWithTrace();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8128290U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} OnDeserialization method failed with the following error.  The method will be called again during the next cache refresh or process restart.:\n{3}", new object[]
					{
						name,
						id,
						parentId,
						ex.ToString()
					}) });
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8128291U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} failed to initialize with the following error:\n{3}", new object[]
				{
					name,
					id,
					parentId,
					ex2.ToString()
				}) });
				throw;
			}
			this.TraceInitialize(persistedStoreProvider, id, parentId, name, status, version);
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x001E2DB4 File Offset: 0x001E0FB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void OnPreCreate()
		{
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x001E2DB6 File Offset: 0x001E0FB6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void OnPostCreate()
		{
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x001E2DB8 File Offset: 0x001E0FB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected override void OnDeserialization()
		{
			if (this.m_Properties != null)
			{
				Hashtable hashtable = new Hashtable(this.m_Properties, StringComparer.InvariantCultureIgnoreCase);
				this.m_Properties = hashtable;
			}
			base.OnDeserialization();
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x001E2DEC File Offset: 0x001E0FEC
		internal new void OnDeserializationWithTrace()
		{
			if (!SPKillSwitch.IsActivated(SPPersistedObject.s_SPEED_ConfigCache_traceSPPersistedObjectOnDeserializationKillSwitch, "08/06/2016", "traceSPPersistedObjectOnDeserialization"))
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769372U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPPersistedObject.OnDeserialization: [{0}][{1}]", new object[]
				{
					base.GetType().FullName,
					this.Id
				}), new ISPScopedPerformanceMonitor[0]))
				{
					this.OnDeserialization();
					return;
				}
			}
			this.OnDeserialization();
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x001E2E88 File Offset: 0x001E1088
		private void InitializeCore(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name)
		{
			this.m_PersistedStoreProvider = persistedStoreProvider;
			this.m_Id = id;
			this.m_ParentId = parentId;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_Name = name.Trim();
		}

		// Token: 0x0400170C RID: 5900
		private long m_Version = (long)SPConstants.InvalidRowVersion;

		// Token: 0x0400170D RID: 5901
		private bool m_WasDeleted;

		// Token: 0x0400170E RID: 5902
		private Guid m_Id = Guid.Empty;

		// Token: 0x0400170F RID: 5903
		private bool m_WasIdUserSet;

		// Token: 0x04001710 RID: 5904
		private SPObjectStatus m_Status;

		// Token: 0x04001711 RID: 5905
		private string m_Name;

		// Token: 0x04001712 RID: 5906
		internal Guid m_ParentId = Guid.Empty;

		// Token: 0x04001713 RID: 5907
		private string m_ToString;

		// Token: 0x04001714 RID: 5908
		private bool m_EnsureOnUpdate;

		// Token: 0x04001715 RID: 5909
		private bool m_InCoreUpdate;

		// Token: 0x04001716 RID: 5910
		internal bool m_SkipCanaryValidation;

		// Token: 0x04001717 RID: 5911
		private bool m_SkipPersistedStoreWriteCheck;

		// Token: 0x04001718 RID: 5912
		internal bool m_SkipObjectCallbackCheck;

		// Token: 0x04001719 RID: 5913
		private ISPPersistedStoreProvider m_PersistedStoreProvider;

		// Token: 0x0400171A RID: 5914
		[Persisted]
		private bool m_DeploymentLocked;

		// Token: 0x0400171B RID: 5915
		[Persisted]
		internal Hashtable m_UpgradedPersistedFields = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));

		// Token: 0x0400171C RID: 5916
		[Persisted]
		private Hashtable m_Properties;

		// Token: 0x0400171D RID: 5917
		internal List<Guid> m_Dependencies;

		// Token: 0x0400171E RID: 5918
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_LastUpdatedUser;

		// Token: 0x0400171F RID: 5919
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_LastUpdatedProcess;

		// Token: 0x04001720 RID: 5920
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_LastUpdatedMachine;

		// Token: 0x04001721 RID: 5921
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private DateTime m_LastUpdatedTime;

		// Token: 0x04001722 RID: 5922
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_LastUpdatedStackTrace;

		// Token: 0x04001723 RID: 5923
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_LastUpdatedThreadId;

		// Token: 0x04001724 RID: 5924
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Guid m_LastUpdatedCorrelationId = Guid.Empty;

		// Token: 0x04001725 RID: 5925
		internal static readonly Guid s_SPEED_ConfigCache_traceSPPersistedObjectOnDeserializationKillSwitch = new Guid("328535a1-63a5-4920-99b4-75d1876850f5");

		// Token: 0x020002B3 RID: 691
		// (Invoke) Token: 0x0600226A RID: 8810
		public delegate void CodeToRunWithRetries();
	}
}
