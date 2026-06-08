using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036EC RID: 14060
	internal class AssociatedIdSetEnumerator : MarshalByRefObject, IAssociatedIdSetEnumerator, IEnumerator<IAssociatedIdSet>, IDisposable, IEnumerator
	{
		// Token: 0x0602083F RID: 133183 RVA: 0x00B42E60 File Offset: 0x00B41060
		internal AssociatedIdSetEnumerator(IAssociation association, object returnStructure, ITypeDescriptor returnTypeDescriptor)
		{
			this.association = association;
			this.returnStructure = returnStructure;
			this.returnTD = returnTypeDescriptor;
			this.identifierTypeDescriptors = new Dictionary<long, ITypeDescriptor>();
			this.typeDescriptorRoots = new Dictionary<long, ITypeDescriptor>();
			this.typeDescriptorRootFirstChilds = new Dictionary<long, ITypeDescriptor>();
			this.typeDescriptorCollections = new Dictionary<long, object>();
			this.finishedState = null;
			this.knownSize = -1;
			this.currentIndex = -1;
			this.destinationIdentifiers = new object[association.GetDestination().GetIdentifierCount()];
			this.sourceIdentifiers = new Dictionary<long, object[]>();
			foreach (IEntity entity in association.GetSources())
			{
				object[] array = new object[entity.GetIdentifierCount()];
				this.sourceIdentifiers.Add(entity.Id, array);
			}
			this.Initialize();
		}

		// Token: 0x06020840 RID: 133184 RVA: 0x00B42F4C File Offset: 0x00B4114C
		private void Initialize()
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(this.returnTD);
			foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = typeDescriptor.GetIdentifier();
				if ((typeDescriptor.IsAssociationSet && (typeDescriptor.GetAssociation() == this.association || (typeDescriptor.GetAssociation().AssociationGroup == this.association.AssociationGroup && this.association.AssociationGroup != null))) || (!typeDescriptor.IsAssociationSet && identifier.GetEntity().Id == this.association.GetDestination().Id))
				{
					this.identifierTypeDescriptors.Add(identifier.Id, typeDescriptor);
				}
			}
			int num = this.association.GetDestination().GetIdentifierCount();
			foreach (IEntity entity in this.association.GetSources())
			{
				num += entity.GetIdentifierCount();
			}
			if (this.identifierTypeDescriptors.Count != num)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultIncorrectIdentifiers"), new object[]
				{
					this.association.Name,
					this.association.GetMethod().GetDataClass().Name,
					this.association.GetMethod().GetDataClass().Namespace
				}));
			}
			foreach (ITypeDescriptor typeDescriptor2 in this.identifierTypeDescriptors.Values)
			{
				ITypeDescriptor typeDescriptor3 = this.FindAndValidateCollectionFirstChild(typeDescriptor2);
				ITypeDescriptor parentTypeDescriptor = typeDescriptor3.GetParentTypeDescriptor();
				this.typeDescriptorRoots.Add(typeDescriptor2.Id, parentTypeDescriptor);
				this.typeDescriptorRootFirstChilds[parentTypeDescriptor.Id] = typeDescriptor3;
			}
			if (this.returnStructure == null)
			{
				this.isStreaming = false;
				this.knownSize = 0;
				return;
			}
			if (this.returnTD.IsCollection)
			{
				this.returnEnumerator = this.returnStructure as IEnumerator;
				this.isStreaming = true;
				return;
			}
			this.isStreaming = false;
			ITypeReflector typeReflector = this.returnTD.GetParameter().TypeReflector;
			foreach (ITypeDescriptor typeDescriptor4 in this.typeDescriptorRoots.Values)
			{
				object obj = typeReflector.Get(typeDescriptor4, this.returnTD, this.returnStructure);
				int collectionSize = typeReflector.GetCollectionSize(typeDescriptor4, obj);
				if (this.knownSize == -1)
				{
					this.knownSize = collectionSize;
				}
				else if (this.knownSize != collectionSize)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultArraySizeMismatch"), new object[]
					{
						this.association.Name,
						this.association.GetMethod().GetDataClass().Name,
						this.association.GetMethod().GetDataClass().Namespace
					}));
				}
				this.typeDescriptorCollections[typeDescriptor4.Id] = obj;
			}
		}

		// Token: 0x06020841 RID: 133185 RVA: 0x00B432CC File Offset: 0x00B414CC
		private ITypeDescriptor FindAndValidateCollectionFirstChild(ITypeDescriptor leaf)
		{
			ITypeDescriptor typeDescriptor = leaf;
			ITypeDescriptor typeDescriptor2 = typeDescriptor.GetParentTypeDescriptor();
			ITypeDescriptor typeDescriptor3 = null;
			while (typeDescriptor != this.returnTD)
			{
				if (typeDescriptor2.IsCollection)
				{
					if (typeDescriptor3 != null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultTooComplex"), new object[]
						{
							this.association.Name,
							this.association.GetMethod().GetDataClass().Name,
							this.association.GetMethod().GetDataClass().Namespace
						}));
					}
					typeDescriptor3 = typeDescriptor;
				}
				typeDescriptor = typeDescriptor2;
				if (typeDescriptor.IsRoot())
				{
					typeDescriptor2 = null;
				}
				else
				{
					typeDescriptor2 = typeDescriptor.GetParentTypeDescriptor();
				}
			}
			if (typeDescriptor3 == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultNoCollection"), new object[]
				{
					this.association.Name,
					this.association.GetMethod().GetDataClass().Name,
					this.association.GetMethod().GetDataClass().Namespace
				}));
			}
			return typeDescriptor3;
		}

		// Token: 0x1700A5E9 RID: 42473
		// (get) Token: 0x06020842 RID: 133186 RVA: 0x00B433EC File Offset: 0x00B415EC
		public IAssociation Association
		{
			get
			{
				this.VerifyNotDisposed();
				return this.association;
			}
		}

		// Token: 0x1700A5EA RID: 42474
		// (get) Token: 0x06020843 RID: 133187 RVA: 0x00B433FC File Offset: 0x00B415FC
		public IAssociatedIdSet Current
		{
			get
			{
				this.VerifyNotDisposed();
				if (this.finishedState != false)
				{
					throw new InvalidOperationException();
				}
				if (this.current == null)
				{
					foreach (ITypeDescriptor typeDescriptor in this.identifierTypeDescriptors.Values)
					{
						ITypeDescriptor typeDescriptor2 = this.typeDescriptorRoots[typeDescriptor.Id];
						ITypeDescriptor typeDescriptor3 = this.typeDescriptorRootFirstChilds[typeDescriptor2.Id];
						object obj = this.typeDescriptorCollections[typeDescriptor3.Id];
						ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
						object obj2 = typeReflector.Get(typeDescriptor, typeDescriptor3, obj);
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (typeDescriptor.IsAssociationSet)
						{
							this.sourceIdentifiers[identifier.GetEntity().Id][(int)identifier.OrdinalNumber] = obj2;
						}
						else
						{
							this.destinationIdentifiers[(int)identifier.OrdinalNumber] = obj2;
						}
					}
					AssociatedIdSet associatedIdSet = new AssociatedIdSet(this.sourceIdentifiers.Count);
					associatedIdSet.SetDestinationIdentity(new Identity(this.destinationIdentifiers));
					foreach (IEntity entity in this.association.GetSources())
					{
						associatedIdSet.SetSourceIdentity(entity, new Identity(this.sourceIdentifiers[entity.Id]));
					}
					this.current = associatedIdSet;
				}
				return this.current;
			}
		}

		// Token: 0x06020844 RID: 133188 RVA: 0x00B435B0 File Offset: 0x00B417B0
		public void Dispose()
		{
			if (this.returnEnumerator != null)
			{
				IDisposable disposable = this.returnEnumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				this.returnEnumerator = null;
			}
			if (this.returnStructure != null)
			{
				IDisposable disposable2 = this.returnStructure as IDisposable;
				if (disposable2 != null)
				{
					disposable2.Dispose();
				}
				this.returnStructure = null;
			}
			this.association = null;
			this.current = null;
			this.destinationIdentifiers = null;
			this.identifierTypeDescriptors = null;
			this.returnTD = null;
			this.sourceIdentifiers = null;
			this.typeDescriptorCollections = null;
			this.typeDescriptorRootFirstChilds = null;
			this.typeDescriptorRoots = null;
			this.disposed = true;
		}

		// Token: 0x06020845 RID: 133189 RVA: 0x00B4364B File Offset: 0x00B4184B
		private void VerifyNotDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultDisposed"));
			}
		}

		// Token: 0x1700A5EB RID: 42475
		// (get) Token: 0x06020846 RID: 133190 RVA: 0x00B4366A File Offset: 0x00B4186A
		object IEnumerator.Current
		{
			get
			{
				this.VerifyNotDisposed();
				return this.Current;
			}
		}

		// Token: 0x06020847 RID: 133191 RVA: 0x00B43678 File Offset: 0x00B41878
		public bool MoveNext()
		{
			this.VerifyNotDisposed();
			this.current = null;
			bool flag;
			if (this.isStreaming)
			{
				flag = this.returnEnumerator.MoveNext();
				if (flag)
				{
					this.typeDescriptorCollections[this.typeDescriptorRootFirstChilds[this.returnTD.Id].Id] = this.returnEnumerator.Current;
				}
			}
			else
			{
				flag = ++this.currentIndex < this.knownSize;
				if (flag)
				{
					ITypeReflector typeReflector = this.returnTD.GetParameter().TypeReflector;
					foreach (ITypeDescriptor typeDescriptor in this.typeDescriptorRoots.Values)
					{
						object obj = this.typeDescriptorCollections[typeDescriptor.Id];
						ITypeDescriptor typeDescriptor2 = this.typeDescriptorRootFirstChilds[typeDescriptor.Id];
						object obj2 = typeReflector.Get(typeDescriptor2, typeDescriptor, obj, this.currentIndex);
						this.typeDescriptorCollections[typeDescriptor2.Id] = obj2;
					}
				}
			}
			this.finishedState = new bool?(!flag);
			return flag;
		}

		// Token: 0x06020848 RID: 133192 RVA: 0x00B437B4 File Offset: 0x00B419B4
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0401A956 RID: 108886
		private IAssociation association;

		// Token: 0x0401A957 RID: 108887
		private object returnStructure;

		// Token: 0x0401A958 RID: 108888
		private IEnumerator returnEnumerator;

		// Token: 0x0401A959 RID: 108889
		private ITypeDescriptor returnTD;

		// Token: 0x0401A95A RID: 108890
		private IAssociatedIdSet current;

		// Token: 0x0401A95B RID: 108891
		private bool isStreaming;

		// Token: 0x0401A95C RID: 108892
		private IDictionary<long, ITypeDescriptor> identifierTypeDescriptors;

		// Token: 0x0401A95D RID: 108893
		private IDictionary<long, ITypeDescriptor> typeDescriptorRoots;

		// Token: 0x0401A95E RID: 108894
		private IDictionary<long, ITypeDescriptor> typeDescriptorRootFirstChilds;

		// Token: 0x0401A95F RID: 108895
		private IDictionary<long, object> typeDescriptorCollections;

		// Token: 0x0401A960 RID: 108896
		private IDictionary<long, object[]> sourceIdentifiers;

		// Token: 0x0401A961 RID: 108897
		private object[] destinationIdentifiers;

		// Token: 0x0401A962 RID: 108898
		private bool? finishedState;

		// Token: 0x0401A963 RID: 108899
		private int knownSize;

		// Token: 0x0401A964 RID: 108900
		private int currentIndex;

		// Token: 0x0401A965 RID: 108901
		private bool disposed;
	}
}
