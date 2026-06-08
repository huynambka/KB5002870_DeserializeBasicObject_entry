using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class AssociatedIdSetEnumerator : MarshalByRefObject, IAssociatedIdSetEnumerator, IEnumerator<IAssociatedIdSet>, IDisposable, IEnumerator
{
	private IAssociation association;

	private object returnStructure;

	private IEnumerator returnEnumerator;

	private ITypeDescriptor returnTD;

	private IAssociatedIdSet current;

	private bool isStreaming;

	private IDictionary<long, ITypeDescriptor> identifierTypeDescriptors;

	private IDictionary<long, ITypeDescriptor> typeDescriptorRoots;

	private IDictionary<long, ITypeDescriptor> typeDescriptorRootFirstChilds;

	private IDictionary<long, object> typeDescriptorCollections;

	private IDictionary<long, object[]> sourceIdentifiers;

	private object[] destinationIdentifiers;

	private bool? finishedState;

	private int knownSize;

	private int currentIndex;

	private bool disposed;

	public IAssociation Association
	{
		get
		{
			VerifyNotDisposed();
			return association;
		}
	}

	public IAssociatedIdSet Current
	{
		get
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Expected O, but got Unknown
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Expected O, but got Unknown
			VerifyNotDisposed();
			if (finishedState != false)
			{
				throw new InvalidOperationException();
			}
			if (current == null)
			{
				foreach (ITypeDescriptor value in identifierTypeDescriptors.Values)
				{
					ITypeDescriptor val2 = typeDescriptorRoots[((IMetadataStruct)value).Id];
					ITypeDescriptor val3 = typeDescriptorRootFirstChilds[((IMetadataStruct)val2).Id];
					object obj = typeDescriptorCollections[((IMetadataStruct)val3).Id];
					ITypeReflector typeReflector = value.GetParameter().TypeReflector;
					object obj2 = typeReflector.Get(value, val3, obj);
					IIdentifier identifier = value.GetIdentifier();
					if (value.IsAssociationSet)
					{
						sourceIdentifiers[((IMetadataStruct)identifier.GetEntity()).Id][identifier.OrdinalNumber] = obj2;
					}
					else
					{
						destinationIdentifiers[identifier.OrdinalNumber] = obj2;
					}
				}
				AssociatedIdSet associatedIdSet = new AssociatedIdSet(sourceIdentifiers.Count);
				associatedIdSet.SetDestinationIdentity(new Identity(destinationIdentifiers));
				foreach (IEntity source in association.GetSources())
				{
					associatedIdSet.SetSourceIdentity(source, new Identity(sourceIdentifiers[((IMetadataStruct)source).Id]));
				}
				current = (IAssociatedIdSet)(object)associatedIdSet;
			}
			return current;
		}
	}

	object IEnumerator.Current
	{
		get
		{
			VerifyNotDisposed();
			return Current;
		}
	}

	internal AssociatedIdSetEnumerator(IAssociation association, object returnStructure, ITypeDescriptor returnTypeDescriptor)
	{
		this.association = association;
		this.returnStructure = returnStructure;
		returnTD = returnTypeDescriptor;
		identifierTypeDescriptors = new Dictionary<long, ITypeDescriptor>();
		typeDescriptorRoots = new Dictionary<long, ITypeDescriptor>();
		typeDescriptorRootFirstChilds = new Dictionary<long, ITypeDescriptor>();
		typeDescriptorCollections = new Dictionary<long, object>();
		finishedState = null;
		knownSize = -1;
		currentIndex = -1;
		destinationIdentifiers = new object[association.GetDestination().GetIdentifierCount()];
		sourceIdentifiers = new Dictionary<long, object[]>();
		foreach (IEntity source in association.GetSources())
		{
			object[] value = new object[source.GetIdentifierCount()];
			sourceIdentifiers.Add(((IMetadataStruct)source).Id, value);
		}
		Initialize();
	}

	private void Initialize()
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(returnTD);
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
		{
			IIdentifier identifier = item.GetIdentifier();
			if ((item.IsAssociationSet && (item.GetAssociation() == association || (item.GetAssociation().AssociationGroup == association.AssociationGroup && association.AssociationGroup != null))) || (!item.IsAssociationSet && ((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)association.GetDestination()).Id))
			{
				identifierTypeDescriptors.Add(((IMetadataStruct)identifier).Id, item);
			}
		}
		int num = association.GetDestination().GetIdentifierCount();
		foreach (IEntity source in association.GetSources())
		{
			num += source.GetIdentifierCount();
		}
		if (identifierTypeDescriptors.Count != num)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultIncorrectIdentifiers"), new object[3]
			{
				((IMetadataStruct)association).Name,
				((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name,
				((IMethodInstance)association).GetMethod().GetDataClass().Namespace
			}));
		}
		foreach (ITypeDescriptor value in identifierTypeDescriptors.Values)
		{
			ITypeDescriptor val4 = FindAndValidateCollectionFirstChild(value);
			ITypeDescriptor parentTypeDescriptor = val4.GetParentTypeDescriptor();
			typeDescriptorRoots.Add(((IMetadataStruct)value).Id, parentTypeDescriptor);
			typeDescriptorRootFirstChilds[((IMetadataStruct)parentTypeDescriptor).Id] = val4;
		}
		if (returnStructure == null)
		{
			isStreaming = false;
			knownSize = 0;
			return;
		}
		if (returnTD.IsCollection)
		{
			returnEnumerator = returnStructure as IEnumerator;
			isStreaming = true;
			return;
		}
		isStreaming = false;
		ITypeReflector typeReflector = returnTD.GetParameter().TypeReflector;
		foreach (ITypeDescriptor value2 in typeDescriptorRoots.Values)
		{
			object obj = typeReflector.Get(value2, returnTD, returnStructure);
			int collectionSize = typeReflector.GetCollectionSize(value2, obj);
			if (knownSize == -1)
			{
				knownSize = collectionSize;
			}
			else if (knownSize != collectionSize)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultArraySizeMismatch"), new object[3]
				{
					((IMetadataStruct)association).Name,
					((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name,
					((IMethodInstance)association).GetMethod().GetDataClass().Namespace
				}));
			}
			typeDescriptorCollections[((IMetadataStruct)value2).Id] = obj;
		}
	}

	private ITypeDescriptor FindAndValidateCollectionFirstChild(ITypeDescriptor leaf)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptor val = leaf;
		ITypeDescriptor val2 = val.GetParentTypeDescriptor();
		ITypeDescriptor val3 = null;
		while (val != returnTD)
		{
			if (val2.IsCollection)
			{
				if (val3 != null)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultTooComplex"), new object[3]
					{
						((IMetadataStruct)association).Name,
						((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name,
						((IMethodInstance)association).GetMethod().GetDataClass().Namespace
					}));
				}
				val3 = val;
			}
			val = val2;
			val2 = ((!val.IsRoot()) ? val.GetParentTypeDescriptor() : null);
		}
		if (val3 == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultNoCollection"), new object[3]
			{
				((IMetadataStruct)association).Name,
				((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name,
				((IMethodInstance)association).GetMethod().GetDataClass().Namespace
			}));
		}
		return val3;
	}

	public void Dispose()
	{
		if (returnEnumerator != null)
		{
			if (returnEnumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
			returnEnumerator = null;
		}
		if (returnStructure != null)
		{
			if (returnStructure is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
			returnStructure = null;
		}
		association = null;
		current = null;
		destinationIdentifiers = null;
		identifierTypeDescriptors = null;
		returnTD = null;
		sourceIdentifiers = null;
		typeDescriptorCollections = null;
		typeDescriptorRootFirstChilds = null;
		typeDescriptorRoots = null;
		disposed = true;
	}

	private void VerifyNotDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_ResultDisposed"));
		}
	}

	public bool MoveNext()
	{
		VerifyNotDisposed();
		current = null;
		bool flag;
		if (isStreaming)
		{
			flag = returnEnumerator.MoveNext();
			if (flag)
			{
				typeDescriptorCollections[((IMetadataStruct)typeDescriptorRootFirstChilds[((IMetadataStruct)returnTD).Id]).Id] = returnEnumerator.Current;
			}
		}
		else
		{
			flag = ++currentIndex < knownSize;
			if (flag)
			{
				ITypeReflector typeReflector = returnTD.GetParameter().TypeReflector;
				foreach (ITypeDescriptor value2 in typeDescriptorRoots.Values)
				{
					object obj = typeDescriptorCollections[((IMetadataStruct)value2).Id];
					ITypeDescriptor val2 = typeDescriptorRootFirstChilds[((IMetadataStruct)value2).Id];
					object value = typeReflector.Get(val2, value2, obj, currentIndex);
					typeDescriptorCollections[((IMetadataStruct)val2).Id] = value;
				}
			}
		}
		finishedState = !flag;
		return flag;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}
}
