using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class Element : IDiffable, ICloneable, IEquatable<Element>, IComparable<Element>
{
	private static readonly string NameId = "Element_Name";

	private static readonly string OwnerId = "Element_Owner";

	private static readonly string DescriptionId = "Element_Description";

	private static Dictionary<CultureInfo, Dictionary<string, string>> resourceNames = new Dictionary<CultureInfo, Dictionary<string, string>>();

	public static readonly string UniqueNameId = BpmProperty.CreateInternalPropertyUniqueName(NameId);

	public static readonly string UniqueOwnerId = BpmProperty.CreateInternalPropertyUniqueName(OwnerId);

	public static readonly string UniqueDescriptionId = BpmProperty.CreateInternalPropertyUniqueName(DescriptionId);

	private BpmPropertyCollection properties = new BpmPropertyCollection();

	private CommentCollection comments = new CommentCollection();

	[XmlIgnore]
	public abstract Guid Guid { get; set; }

	[XmlIgnore]
	public virtual BpmPropertyText Name
	{
		get
		{
			return Properties[UniqueNameId] as BpmPropertyText;
		}
		set
		{
			BpmPropertyText bpmPropertyText = (BpmPropertyText)Properties[UniqueNameId];
			bpmPropertyText.CopyFrom(value);
		}
	}

	[XmlIgnore]
	public virtual BpmPropertyUser Owner
	{
		get
		{
			return Properties[UniqueOwnerId] as BpmPropertyUser;
		}
		set
		{
			BpmPropertyUser bpmPropertyUser = (BpmPropertyUser)Properties[UniqueOwnerId];
			bpmPropertyUser.CopyFrom(value);
		}
	}

	[XmlIgnore]
	public virtual BpmPropertyLongText Description
	{
		get
		{
			return Properties[UniqueDescriptionId] as BpmPropertyLongText;
		}
		set
		{
			BpmPropertyLongText bpmPropertyLongText = (BpmPropertyLongText)Properties[UniqueDescriptionId];
			bpmPropertyLongText.CopyFrom(value);
		}
	}

	[XmlArray]
	public virtual BpmPropertyCollection Properties => properties;

	[XmlArray]
	public virtual CommentCollection Comments => comments;

	protected Element()
	{
		BpmPropertyText value = new BpmPropertyText
		{
			UniqueName = BpmProperty.CreateInternalPropertyUniqueName(NameId),
			DisplayName = GetResourceProperty(NameId + "_Name"),
			Description = GetResourceProperty(NameId + "_Description"),
			Visible = true,
			Required = false,
			Text = string.Empty
		};
		properties.Add(value);
		BpmPropertyLongText value2 = new BpmPropertyLongText
		{
			UniqueName = BpmProperty.CreateInternalPropertyUniqueName(DescriptionId),
			DisplayName = GetResourceProperty(DescriptionId + "_Name"),
			Description = GetResourceProperty(DescriptionId + "_Description"),
			Visible = true,
			Required = false,
			Text = string.Empty
		};
		properties.Add(value2);
		BpmPropertyUser value3 = new BpmPropertyUser
		{
			UniqueName = BpmProperty.CreateInternalPropertyUniqueName(OwnerId),
			DisplayName = GetResourceProperty(OwnerId + "_Name"),
			Description = GetResourceProperty(OwnerId + "_Description"),
			Visible = true,
			Login = string.Empty,
			Required = false
		};
		properties.Add(value3);
	}

	public abstract object Clone();

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Element))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		foreach (BpmProperty property in properties)
		{
			if (property.Visible)
			{
				BpmProperty bpmProperty2 = ((Element)oldValue).properties[property.UniqueName];
				if (bpmProperty2 == null)
				{
					diffCollection.Add(new Diff(property.DisplayName, Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), property.GetFieldsString()));
					hashtable.Add(property.UniqueName, property.UniqueName);
				}
				else
				{
					diffCollection.AddRange(property.Diff(bpmProperty2));
					hashtable.Add(property.UniqueName, property.UniqueName);
				}
			}
		}
		foreach (BpmProperty property2 in ((Element)oldValue).properties)
		{
			if (property2.Visible && hashtable[property2.UniqueName] == null)
			{
				diffCollection.Add(new Diff(property2.DisplayName, property2.GetFieldsString(), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
		DiffComments(diffCollection, ((Element)oldValue).comments);
		return diffCollection;
	}

	private void DiffComments(DiffCollection diffs, CommentCollection old)
	{
		IComparer keyComparer = new KeyCommentComparer();
		IComparer valueComparer = new ValueCommentComparer();
		CommentCollection newCollection = (CommentCollection)Comments.Clone();
		CommentCollection oldCollection = (CommentCollection)old.Clone();
		string header = string.Format(CultureInfo.CurrentCulture, Helper.GetString("CommentCollection_FieldChangedFormat", Helper.GetCurrentUICulture()));
		DiffCollection collection = GeneralComparer(newCollection, oldCollection, keyComparer, valueComparer, header);
		diffs.AddRange(collection);
	}

	private static DiffCollection GeneralComparer(ISortableCollection newCollection, ISortableCollection oldCollection, IComparer keyComparer, IComparer valueComparer, string header)
	{
		DiffCollection diffCollection = new DiffCollection();
		newCollection?.Sort(keyComparer);
		oldCollection?.Sort(keyComparer);
		foreach (object item in newCollection)
		{
			if (item == null)
			{
				continue;
			}
			bool flag = false;
			int num = 0;
			while (!flag && num < oldCollection.Count)
			{
				object obj = oldCollection[num];
				if (obj != null && keyComparer.Compare(item, obj) == 0)
				{
					if (valueComparer.Compare(item, obj) != 0)
					{
						diffCollection.Add(new Diff(header, item.ToString(), obj.ToString()));
					}
					oldCollection.Remove(obj);
					flag = true;
				}
				num++;
			}
			if (!flag)
			{
				diffCollection.Add(new Diff(header, Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), item.ToString()));
			}
		}
		foreach (object item2 in oldCollection)
		{
			if (item2 != null)
			{
				diffCollection.Add(new Diff(header, item2.ToString(), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
		return diffCollection;
	}

	public virtual void CopyFrom(Element element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		properties = (BpmPropertyCollection)element.properties.Clone();
		comments = (CommentCollection)element.comments.Clone();
	}

	public virtual void Validate()
	{
		Name.Required = false;
		if (Guid.Empty == Guid)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidElementField", Helper.GetCurrentUICulture()), new object[3]
			{
				"Guid",
				GetType(),
				Guid
			});
			throw new BpmException(msg, ErrorCode.InvalidElementField);
		}
		try
		{
			foreach (BpmProperty property in properties)
			{
				if (null != property)
				{
					property.Validate();
				}
			}
			foreach (Comment comment in Comments)
			{
				comment?.Validate();
			}
		}
		catch (Exception ex)
		{
			if (ex is BpmException)
			{
				string msg2 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidElement", Helper.GetCurrentUICulture()), new object[2]
				{
					GetType(),
					Guid
				});
				throw new BpmException(msg2, ex, ErrorCode.InvalidElement);
			}
			throw;
		}
	}

	public bool Equals(Element other)
	{
		return other?.Guid.Equals(Guid) ?? false;
	}

	public int CompareTo(Element other)
	{
		if (other != null)
		{
			if (null != Name)
			{
				return Name.CompareTo(other.Name);
			}
			if (null == other.Name)
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	private static string GetResourceProperty(string prop)
	{
		lock (resourceNames)
		{
			CultureInfo currentUICulture = Helper.GetCurrentUICulture();
			if (!resourceNames.ContainsKey(currentUICulture))
			{
				resourceNames[currentUICulture] = new Dictionary<string, string>();
			}
			if (!resourceNames[currentUICulture].ContainsKey(prop))
			{
				resourceNames[currentUICulture][prop] = Helper.GetString(prop, currentUICulture);
			}
			return resourceNames[currentUICulture][prop];
		}
	}
}
