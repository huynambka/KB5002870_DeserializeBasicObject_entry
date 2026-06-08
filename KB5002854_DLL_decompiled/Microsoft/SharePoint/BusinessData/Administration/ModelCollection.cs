using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ModelCollection : IEnumerable<Model>, IEnumerable
{
	private enum Mode
	{
		NameSearch,
		ChildEntitySearch
	}

	private string name;

	private IList<Model> models = new List<Model>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	private Mode searchMode;

	private Entity childEntity;

	internal ModelCollection(string nameSearch, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (nameSearch == null)
		{
			throw new ArgumentNullException("nameSearch");
		}
		if (nameSearch != null && nameSearch.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		this.metadataCatalog = metadataCatalog;
		name = nameSearch;
		searchMode = Mode.NameSearch;
	}

	internal ModelCollection(Entity child)
	{
		metadataCatalog = child.MetadataCatalog;
		childEntity = child;
		searchMode = Mode.ChildEntitySearch;
	}

	public IEnumerator<Model> GetEnumerator()
	{
		EnsureModels();
		return models.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Model Create(string modelName, bool isCached)
	{
		return Model.Create(modelName, isCached, metadataCatalog);
	}

	internal void EnsureModels()
	{
		models.Clear();
		ModelStruct[] array = null;
		switch (searchMode)
		{
		case Mode.ChildEntitySearch:
		{
			array = metadataCatalog.ServiceApplicationProxy.GetModelsByEntityId(childEntity.Id, metadataCatalog.PartitionId);
			ModelStruct[] array3 = array;
			foreach (ModelStruct modelStruct2 in array3)
			{
				models.Add(new Model(modelStruct2.Id, modelStruct2.Name, modelStruct2.IsCached, modelStruct2.ObjectVersion, metadataCatalog));
			}
			break;
		}
		case Mode.NameSearch:
		{
			array = metadataCatalog.ServiceApplicationProxy.GetModelsByName(name, CultureInfo.CurrentUICulture.LCID, metadataCatalog.PartitionId);
			ModelStruct[] array2 = array;
			foreach (ModelStruct modelStruct in array2)
			{
				models.Add(new Model(modelStruct.Id, modelStruct.Name, modelStruct.IsCached, modelStruct.ObjectVersion, metadataCatalog));
			}
			break;
		}
		}
	}
}
