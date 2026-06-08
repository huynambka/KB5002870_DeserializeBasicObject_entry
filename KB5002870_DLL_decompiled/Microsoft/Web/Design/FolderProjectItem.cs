using System;
using System.Collections;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class FolderProjectItem : ProjectItem, IFolderProjectItem
{
	protected IFPACWebFolderProjectItem _fpacWebFolderProjectItem;

	ICollection IFolderProjectItem.Children
	{
		get
		{
			try
			{
				IFPACWebProjectItemEnum iFPACWebProjectItemEnum = _fpacWebFolderProjectItem.Children();
				IFPACWebProjectItem[] array = new IFPACWebProjectItem[1];
				ArrayList arrayList = new ArrayList();
				int num = (arrayList.Capacity = iFPACWebProjectItemEnum.Count());
				for (int i = 0; i < num; i++)
				{
					IProjectItem projectItem = null;
					if (iFPACWebProjectItemEnum.Next(1, array) != 1)
					{
						throw new Exception("Invalid # of items returned from IFPACWebProjectItemEnum");
					}
					projectItem = ((!(array[0] is IFPACWebFolderProjectItem)) ? ((ProjectItem)new DocumentProjectItem(_webApplication, array[0])) : ((ProjectItem)new FolderProjectItem(_webApplication, array[0])));
					arrayList.Add(projectItem);
				}
				return arrayList;
			}
			catch
			{
				return null;
			}
		}
	}

	internal FolderProjectItem(WebApplication webApplication, IFPACWebProjectItem fpacWebProjectItem)
		: base(webApplication, fpacWebProjectItem)
	{
		_fpacWebFolderProjectItem = (IFPACWebFolderProjectItem)fpacWebProjectItem;
	}

	public override void Dispose()
	{
		_fpacWebFolderProjectItem = null;
		base.Dispose();
	}

	IDocumentProjectItem IFolderProjectItem.AddDocument(string name, byte[] content)
	{
		try
		{
			IFPACWebProjectItem iFPACWebProjectItem = _fpacWebFolderProjectItem.AddDocument(name, content, content.Length);
			IDocumentProjectItem result = null;
			if (iFPACWebProjectItem != null)
			{
				result = new DocumentProjectItem(_webApplication, iFPACWebProjectItem);
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	IFolderProjectItem IFolderProjectItem.AddFolder(string name)
	{
		try
		{
			IFolderProjectItem result = null;
			IFPACWebFolderProjectItem iFPACWebFolderProjectItem = _fpacWebFolderProjectItem.AddFolder(name);
			if (iFPACWebFolderProjectItem != null)
			{
				result = new FolderProjectItem(_webApplication, (IFPACWebProjectItem)iFPACWebFolderProjectItem);
			}
			return result;
		}
		catch
		{
			return null;
		}
	}
}
