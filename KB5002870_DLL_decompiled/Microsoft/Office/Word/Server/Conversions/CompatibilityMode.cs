namespace Microsoft.Office.Word.Server.Conversions;

public enum CompatibilityMode
{
	Word2003 = 11,
	Word2007 = 12,
	Word2010 = 14,
	Word2013 = 15,
	MaintainCurrentSetting = 0,
	Current = -1
}
