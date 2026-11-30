using Bogus;
using iBudget.DAO.Entities;
using Shared;

namespace iBudget.Models.FakeModels;

public static class ProposalFakeModel
{
    public static List<ProposalModel> GetProposalFakeModelList(
        int quantity,
        IReadOnlyList<PersonModel> persons,
        IReadOnlyList<ItemModel> items
    )
    {
        var proposalContentFaker = new Faker<ProposalContentModel>(Constants.DefaultSystemLanguage)
            .RuleFor(c => c.Item, f => f.PickRandom<ItemModel>(items))
            .RuleFor(c => c.Quantity, f => f.Random.Int(1, 10));

        var proposalFaker = new Faker<ProposalModel>(Constants.DefaultSystemLanguage)
            .RuleFor(c => c.ModificationDate, f => f.Date.Past())
            .RuleFor(c => c.Discount, f => f.Random.Decimal(0, 10))
            .RuleFor(c => c.GUID, f => f.Random.Guid())
            .RuleFor(c => c.Person, f => f.PickRandom<PersonModel>(persons))
            .RuleFor(c => c.ProposalContent, f => proposalContentFaker.Generate(2).ToList());

        return proposalFaker.Generate(quantity);
    }
}