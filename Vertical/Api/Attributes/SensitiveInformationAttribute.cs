namespace Api.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class SensitiveInformationAttribute : Attribute;
}