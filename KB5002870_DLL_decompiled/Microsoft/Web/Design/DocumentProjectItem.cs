using System.IO;
using System.Text;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class DocumentProjectItem : ProjectItem, IDocumentProjectItem
{
	internal DocumentProjectItem(WebApplication webApplication, IFPACWebProjectItem fpacWebProjectItem)
		: base(webApplication, fpacWebProjectItem)
	{
	}

	Stream IDocumentProjectItem.GetContents()
	{
		Stream result = null;
		byte[] array = null;
		try
		{
			string text = _fpacWebProjectItem.Contents();
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			int byteCount = uTF8Encoding.GetByteCount(text);
			array = new byte[byteCount];
			uTF8Encoding.GetBytes(text.ToCharArray(), 0, text.Length, array, 0);
		}
		catch
		{
			array = null;
		}
		finally
		{
			if (array != null)
			{
				result = new MemoryStream(array);
			}
		}
		return result;
	}

	internal void InternalOpen()
	{
		_fpacWebProjectItem.Open();
	}

	void IDocumentProjectItem.Open()
	{
		if (_webApplication != null && _webApplication.UIService != null)
		{
			_webApplication.UIService.OpenDocument(this);
		}
		else
		{
			InternalOpen();
		}
	}
}
