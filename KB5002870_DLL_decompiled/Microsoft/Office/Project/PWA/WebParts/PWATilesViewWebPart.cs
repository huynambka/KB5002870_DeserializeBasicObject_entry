using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

internal class PWATilesViewWebPart : TilesViewWebPart
{
	private List<TileData> _tiles;

	private string _viewTitle;

	private string _webPartQualifier;

	protected override string ViewTitle => _viewTitle;

	protected override string CustomContextInfoJson
	{
		get
		{
			PermissionBitmask globalPermissions = PJContext.Current.Security.GetGlobalPermissions();
			bool flag = !globalPermissions[PSSecurityGlobalPermission.ManageServerConfiguration];
			return string.Format(CultureInfo.InvariantCulture, "ctx.HideRemoveLink = {0};", new object[1] { flag ? "1" : "0" });
		}
	}

	internal PWATilesViewWebPart()
	{
		_tiles = new List<TileData>(10);
		((TilesViewWebPart)this).BaseViewID = 2.ToString();
		((Part)(object)this).ChromeType = PartChromeType.None;
	}

	protected override TileData[] GetTiles()
	{
		return _tiles.ToArray();
	}

	protected override string GetWebPartQualifier()
	{
		if (_webPartQualifier != null)
		{
			return _webPartQualifier;
		}
		return ((TilesViewWebPart)this).GetWebPartQualifier();
	}

	internal void SetViewTitle(string title)
	{
		_viewTitle = title;
	}

	internal int GetTileCount()
	{
		return _tiles.Count;
	}

	internal void SetWebPartQualifier(string webPartQualifier)
	{
		if (string.IsNullOrEmpty(webPartQualifier))
		{
			throw new ArgumentException("Cannot set webpart qualifier as null or empty string", "webPartQualifier");
		}
		_webPartQualifier = webPartQualifier;
	}

	internal void AddTile(TileData tileData)
	{
		if (tileData == null)
		{
			throw new ArgumentNullException("tileData", "Cannot add a null Tile");
		}
		_tiles.Add(tileData);
	}
}
