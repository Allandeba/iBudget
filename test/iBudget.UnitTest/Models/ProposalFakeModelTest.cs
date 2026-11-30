using iBudget.DAO.Entities;
using iBudget.Models.FakeModels;

namespace iBudget.UnitTest.Models;

public class ProposalFakeModelTest
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(101, 201)]
    public void UsesTheSuppliedPersonAndItem(int personId, int itemId)
    {
        var person = new PersonModel { PersonId = personId };
        var item = new ItemModel { ItemId = itemId };

        var proposals = ProposalFakeModel.GetProposalFakeModelList(3, new[] { person }, new[] { item });

        Assert.Equal(3, proposals.Count);
        Assert.All(proposals, proposal =>
        {
            Assert.Same(person, proposal.Person);
            Assert.Equal(2, proposal.ProposalContent.Count);
            Assert.All(proposal.ProposalContent, content => Assert.Same(item, content.Item));
        });
    }
}
