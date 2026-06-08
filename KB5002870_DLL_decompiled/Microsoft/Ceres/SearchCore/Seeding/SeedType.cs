using System.Globalization;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SeedType
{
	internal static SeedType Normal { get; private set; }

	internal static SeedType Live { get; private set; }

	internal string Name { get; private set; }

	static SeedType()
	{
		Normal = new SeedType
		{
			Name = "Seeding"
		};
		Live = new SeedType
		{
			Name = "LiveSeeding"
		};
	}

	internal string GetRecipientId(string indexSystem, string indexCell)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}/{2}", new object[3] { Name, indexSystem, indexCell });
	}
}
