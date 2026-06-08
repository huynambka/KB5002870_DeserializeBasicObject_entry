using System.Data;

namespace Microsoft.SharePoint.JSGrid;

public delegate bool ObjectBuilderFromLocalized(DataRow row, string fieldKey, string localizedValue, out object createdObject);
