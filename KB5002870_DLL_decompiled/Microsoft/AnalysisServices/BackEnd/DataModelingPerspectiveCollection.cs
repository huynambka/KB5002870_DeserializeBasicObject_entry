using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingPerspectiveCollection : DataModelingObjectCollection<DataModelingPerspective>
{
	public static string ObjectType => StorageSR.PerspectiveCollectionObjectType;

	public DataModelingPerspectiveCollection(DataModelingSandbox sandbox)
		: base(sandbox)
	{
		base.Sandbox.SuspendImpact();
		Load();
		using (IEnumerator<DataModelingPerspective> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingPerspective current = enumerator.Current;
				current.ItemAdded += Perspective_ItemAdded;
				current.ItemRemoved += Perspective_ItemRemoved;
			}
		}
		base.Sandbox.ResumeImpact();
	}

	protected override void WriteToServer(bool updateAmo)
	{
	}

	protected override IEnumerable<DataModelingPerspective> ReadFromServer()
	{
		return null;
	}

	protected override void OnItemAdded(DataModelingPerspective newItem)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[2] { "Perspectives", newItem.Name }));
		newItem.ItemAdded += Perspective_ItemAdded;
		newItem.ItemRemoved += Perspective_ItemRemoved;
		base.OnItemAdded(newItem);
	}

	protected override void OnItemRemoved(DataModelingPerspective item)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		base.Sandbox.RegisterImpactDelete(new ObjectPath(new string[2] { "Perspectives", item.Name }));
		item.ItemAdded -= Perspective_ItemAdded;
		item.ItemRemoved -= Perspective_ItemRemoved;
		base.OnItemRemoved(item);
	}

	protected override void OnItemPropertyChanged(DataModelingPerspective item, PropertyValueChangedEventArgs e)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a5: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Name))) == 0)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[2]
			{
				"Perspectives",
				(string)e.OldValue
			}), new ObjectPath(new string[2] { "Perspectives", item.Name }));
			base.OnItemPropertyChanged(item, e);
			return;
		}
		string text = null;
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Description))) == 0)
		{
			text = "Description";
		}
		if (text != null)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Perspectives", item.Name, text }));
		}
		else
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[2] { "Perspectives", item.Name }));
		}
		base.OnItemPropertyChanged(item, e);
	}

	internal virtual bool CheckForDeletedReferences()
	{
		return false;
	}

	internal virtual DataModelingPerspective CreatePerspective()
	{
		return null;
	}

	internal static DataModelingPerspectiveCollection CreatePerspectiveCollection(DataModelingSandbox sandbox)
	{
		if (sandbox.IsTabularMetadata)
		{
			return new DataModelingPerspectiveCollectionTabular(sandbox);
		}
		return new DataModelingPerspectiveCollectionAmo(sandbox);
	}

	private static int GetInPerspectiveObjectsCount(DataModelingPerspective modelingPerspective, string tableName)
	{
		int num = 0;
		foreach (IDataModelingObjectReference item in modelingPerspective)
		{
			string[] array = new string[0];
			if (item.ObjectPath.MatchStart(new string[2] { "Tables", tableName }, ref array))
			{
				num++;
			}
		}
		return num;
	}

	private void RegisterImpactObjectsRemovedFromPerspective(DataModelingPerspective modelingPerspective, IList objectPathsOfRemovedItems)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		foreach (object objectPathsOfRemovedItem in objectPathsOfRemovedItems)
		{
			ObjectPath val = (ObjectPath)((objectPathsOfRemovedItem is ObjectPath) ? objectPathsOfRemovedItem : null);
			CheckIndirectObjectChangeInPerspective(modelingPerspective, val, isObjectAddedIntoPerspective: false);
			RegisterImpactObjectChangedInPerspective(modelingPerspective, val, NotifyCollectionChangedAction.Remove);
			IDataModelingObjectReference mentionedAllowedTypeObjectReference = modelingPerspective.GetMentionedAllowedTypeObjectReference(val);
			string parentTableName = DataModelingPerspective.GetParentTableName(mentionedAllowedTypeObjectReference);
			if (GetInPerspectiveObjectsCount(modelingPerspective, parentTableName) == 0)
			{
				ObjectPath objectPath = new ObjectPath(new string[3] { "Tables", parentTableName, "Skeleton" });
				RegisterImpactObjectChangedInPerspective(modelingPerspective, objectPath, NotifyCollectionChangedAction.Remove);
			}
		}
	}

	private void RegisterImpactObjectsAddedIntoPerspective(DataModelingPerspective modelingPerspective, IList objectPathsOfAddedItems)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		foreach (object objectPathsOfAddedItem in objectPathsOfAddedItems)
		{
			ObjectPath val = (ObjectPath)((objectPathsOfAddedItem is ObjectPath) ? objectPathsOfAddedItem : null);
			IDataModelingObjectReference mentionedAllowedTypeObjectReference = modelingPerspective.GetMentionedAllowedTypeObjectReference(val);
			string parentTableName = DataModelingPerspective.GetParentTableName(mentionedAllowedTypeObjectReference);
			int inPerspectiveObjectsCount = GetInPerspectiveObjectsCount(modelingPerspective, parentTableName);
			if (inPerspectiveObjectsCount == 1)
			{
				ObjectPath objectPath = new ObjectPath(new string[3] { "Tables", parentTableName, "Skeleton" });
				RegisterImpactObjectChangedInPerspective(modelingPerspective, objectPath, NotifyCollectionChangedAction.Add);
			}
			RegisterImpactObjectChangedInPerspective(modelingPerspective, val, NotifyCollectionChangedAction.Add);
			CheckIndirectObjectChangeInPerspective(modelingPerspective, val, isObjectAddedIntoPerspective: true);
		}
	}

	private void CheckIndirectObjectChangeInPerspective(DataModelingPerspective modelingPerspective, ObjectPath path, bool isObjectAddedIntoPerspective)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		string[] array = default(string[]);
		if (!path.Match(new string[4] { "Tables", null, "Columns", null }, ref array))
		{
			return;
		}
		NotifyCollectionChangedAction action = ((!isObjectAddedIntoPerspective) ? NotifyCollectionChangedAction.Remove : NotifyCollectionChangedAction.Add);
		ColumnRef columnRef = new ColumnRef(array[0], array[1]);
		foreach (Relationship item in base.Sandbox.Relationships.RelationshipCollection)
		{
			ColumnRef columnRef2 = new ColumnRef(item.FromColumn.Table.Name, item.FromColumn.Name);
			ColumnRef columnRef3 = new ColumnRef(item.ToColumn.Table.Name, item.ToColumn.Name);
			if ((columnRef == columnRef2 && modelingPerspective.Contains(columnRef3)) || (columnRef == columnRef3 && modelingPerspective.Contains(columnRef2)))
			{
				ObjectPath objectPath = new ObjectPath(new string[9]
				{
					"Relationships",
					"FromTable",
					item.FromColumn.Table.Name,
					"FromColumn",
					item.FromColumn.Name,
					"ToTable",
					item.ToColumn.Table.Name,
					"ToColumn",
					item.ToColumn.Name
				});
				RegisterImpactObjectChangedInPerspective(modelingPerspective, objectPath, action);
			}
		}
	}

	protected void RegisterImpactObjectChangedInPerspective(DataModelingPerspective modelingPerspective, ObjectPath objectPath, NotifyCollectionChangedAction action)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2] { "Perspectives", modelingPerspective.Name });
		switch (action)
		{
		case NotifyCollectionChangedAction.Add:
			base.Sandbox.RegisterImpactCreate(ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, objectPath }));
			break;
		case NotifyCollectionChangedAction.Remove:
			base.Sandbox.RegisterImpactDelete(ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, objectPath }));
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			break;
		}
	}

	private void Perspective_ItemAdded(object sender, NotifyCollectionChangedEventArgs e)
	{
		DataModelingPerspective modelingPerspective = sender as DataModelingPerspective;
		RegisterImpactObjectsAddedIntoPerspective(modelingPerspective, e.NewItems);
		UpdateServer();
	}

	private void Perspective_ItemRemoved(object sender, NotifyCollectionChangedEventArgs e)
	{
		DataModelingPerspective modelingPerspective = sender as DataModelingPerspective;
		RegisterImpactObjectsRemovedFromPerspective(modelingPerspective, e.OldItems);
		UpdateServer();
	}
}
