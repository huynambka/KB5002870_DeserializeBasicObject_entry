using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConsoleNodeCollection : System.Collections.CollectionBase, ICollection<ConsoleNode>, IEnumerable<ConsoleNode>, IEnumerable
{
	internal const string ConfigMenuKey = "ConfigMenu";

	private Hashtable nodeHash;

	private ConsoleNode myParent;

	public static bool IsSynchronized => false;

	public ConsoleNode this[int index]
	{
		get
		{
			return (ConsoleNode)((IList)this)[index];
		}
		set
		{
			((IList)this)[index] = value;
		}
	}

	public static object SyncRoot => null;

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private ConsoleNodeCollection()
	{
	}

	internal ConsoleNodeCollection(ConsoleNode parentNode)
	{
		nodeHash = new Hashtable();
		myParent = parentNode;
	}

	private static bool ShouldAddNode(ConsoleNode node)
	{
		if (node.UIVersion == 0)
		{
			return true;
		}
		return node.UIVersion == SPContext.Current.Web.UIVersion;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(ConsoleNode node)
	{
		if (!ShouldAddNode(node))
		{
			return;
		}
		if (node != null && !string.IsNullOrEmpty(node.ChangedNodeId) && nodeHash.ContainsKey(node.ChangedNodeId))
		{
			if (node.ConfigMenu == ConfigMenuOptions.Modify)
			{
				if (nodeHash[node.ChangedNodeId] is ConsoleNode consoleNode)
				{
					if (!string.IsNullOrEmpty(node.Text))
					{
						consoleNode.Text = node.Text;
					}
					if (!string.IsNullOrEmpty(node.ImageUrl))
					{
						consoleNode.ImageUrl = node.ImageUrl;
						consoleNode.UseActionImageUrl = false;
					}
					if (!string.IsNullOrEmpty(node.Description))
					{
						consoleNode.Description = node.Description;
					}
					if (!string.IsNullOrEmpty(node.Id))
					{
						consoleNode.Id = node.Id;
					}
					if (node.Sequence != 0)
					{
						consoleNode.Sequence = node.Sequence;
					}
					if (node.MenuGroupId != 0)
					{
						consoleNode.MenuGroupId = node.MenuGroupId;
					}
				}
			}
			else if (node.ConfigMenu == ConfigMenuOptions.Replace)
			{
				if (nodeHash[node.ChangedNodeId] is ConsoleNode consoleNode2)
				{
					if (consoleNode2.ConfigMenu == ConfigMenuOptions.Add)
					{
						node.ConfigMenu = ConfigMenuOptions.Add;
						if (node.Attributes != null)
						{
							node.Attributes.Remove("ConfigMenu");
							node.Attributes.Add("ConfigMenu", ConfigMenuOptions.Add.ToString());
						}
					}
					Remove(consoleNode2);
				}
				nodeHash.Remove(node.ChangedNodeId);
				addNodeToCollection(node);
			}
			else if (node.ConfigMenu == ConfigMenuOptions.Delete && nodeHash[node.ChangedNodeId] is ConsoleNode consoleNode3)
			{
				if (consoleNode3.ConfigMenu != ConfigMenuOptions.Add)
				{
					consoleNode3.ConfigMenu = ConfigMenuOptions.Delete;
				}
				else
				{
					Remove(consoleNode3);
				}
			}
		}
		else
		{
			addNodeToCollection(node);
		}
	}

	private void addNodeToCollection(ConsoleNode node)
	{
		base.List.Add(node);
		node.ParentNode = myParent;
		if (!string.IsNullOrEmpty(node.OriginalId))
		{
			nodeHash.Add(node.OriginalId, node);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Remove(int index)
	{
		if (index > checked(base.Count - 1) || index < 0)
		{
			ULS.SendTraceTag(913274486u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Attempted to access a ConsoleNode out of range in the ConsoleNodeCollection.");
			throw new ArgumentOutOfRangeException("index");
		}
		base.List.RemoveAt(index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator GetEnumerator()
	{
		return base.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(ConsoleNode value)
	{
		return ((IList)this).Contains((object)value);
	}

	public void Insert(int index, ConsoleNode value)
	{
		((IList)this).Insert(index, (object)value);
	}

	public int IndexOf(ConsoleNode value)
	{
		return ((IList)this).IndexOf((object)value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(ConsoleNode[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(ConsoleNode node)
	{
		for (int i = 0; i < base.Count; i = checked(i + 1))
		{
			if (this[i] == node)
			{
				Remove(i);
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<ConsoleNode> IEnumerable<ConsoleNode>.GetEnumerator()
	{
		return GetEnumerator() as IEnumerator<ConsoleNode>;
	}
}
