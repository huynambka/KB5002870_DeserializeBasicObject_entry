using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MethodCollection : IEnumerable<Method>, IEnumerable
{
	private Entity entity;

	private IList<Method> methods = new List<Method>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal MethodCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	public IEnumerator<Method> GetEnumerator()
	{
		EnsureMethods();
		return methods.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Method>)this).GetEnumerator();
	}

	public Method Create(string name, bool isCached, bool isStatic, string lobName)
	{
		return Method.Create(name, isCached, isStatic, lobName, entity, metadataCatalog);
	}

	private void EnsureMethods()
	{
		methods.Clear();
		MethodStruct[] methodsForDataClass = metadataCatalog.ServiceApplicationProxy.GetMethodsForDataClass(entity.Id, entity.MetadataCatalog.PartitionId);
		MethodStruct[] array = methodsForDataClass;
		foreach (MethodStruct methodStruct in array)
		{
			methods.Add(new Method(methodStruct.Id, methodStruct.Name, methodStruct.IsCached, methodStruct.ObjectVersion, methodStruct.EntityId, methodStruct.IsStatic, methodStruct.LobName, metadataCatalog));
		}
	}
}
