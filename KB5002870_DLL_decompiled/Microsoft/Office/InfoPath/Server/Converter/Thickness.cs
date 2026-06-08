namespace Microsoft.Office.InfoPath.Server.Converter;

internal class Thickness : SideValues<Length>
{
	internal new Thickness Clone()
	{
		Thickness thickness = new Thickness();
		CopyMembersTo(thickness);
		return thickness;
	}

	internal bool AllSidesInitializedAndEqualTo(Length length)
	{
		if (base.AllValuesInitialized && base.AllValuesEqual && base.Right.Type == length.Type && base.Right.Value == length.Value)
		{
			return true;
		}
		return false;
	}
}
