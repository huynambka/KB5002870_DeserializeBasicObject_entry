using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class BookingTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "BOOKING_TYPE_COMMITTED";
			dictionary[1] = "BOOKING_TYPE_PROPOSED";
			return dictionary;
		}
	}

	public BookingTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
