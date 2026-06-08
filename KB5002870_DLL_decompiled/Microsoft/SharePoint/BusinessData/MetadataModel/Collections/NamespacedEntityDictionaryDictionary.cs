using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamespacedEntityDictionaryDictionary : ReadOnlyNamedDictionary<INamedEntityDictionary>, INamespacedEntityDictionaryDictionary, IReadOnlyNamedDictionary<INamedEntityDictionary>, IReadOnlyDictionary<string, INamedEntityDictionary>, IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<IEntity>, IEnumerable
{
	public override KeyValuePair<string, INamedEntityDictionary> this[int index] => base[index];

	public int EntityCount
	{
		get
		{
			int num = 0;
			foreach (NamedEntityDictionary value in base.Values)
			{
				num += value.Count;
			}
			return num;
		}
	}

	public NamespacedEntityDictionaryDictionary()
		: base(5)
	{
	}

	public NamespacedEntityDictionaryDictionary(int size)
		: base(size)
	{
	}

	internal void AddEntity(IEntity e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetValue(((IDataClass)e).Namespace, out var value))
		{
			value = (INamedEntityDictionary)(object)new NamedEntityDictionary();
			Set(((IDataClass)e).Namespace, value);
		}
		IEntity val = default(IEntity);
		if (!((IReadOnlyDictionary<string, IEntity>)(object)value).TryGetValue(((IMetadataStruct)e).Name, ref val))
		{
			((NamedEntityDictionary)(object)value).Set(((IMetadataStruct)e).Name, e);
			return;
		}
		throw new DuplicateMetadataObjectException((IMetadataObject)(object)val, "Name", ExceptionHelper.Instance);
	}

	IEnumerator<IEntity> IEnumerable<IEntity>.GetEnumerator()
	{
		List<IEntity> list = new List<IEntity>(16);
		foreach (INamedEntityDictionary value in base.Values)
		{
			list.AddRange(((IReadOnlyDictionary<string, IEntity>)(object)value).Values);
		}
		return list.GetEnumerator();
	}

	IEnumerator<IEntity> INamespacedEntityDictionaryDictionary.GetEnumerator()
	{
		return ((IEnumerable<IEntity>)this).GetEnumerator();
	}
}
