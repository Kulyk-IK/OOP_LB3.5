using Microsoft.VisualStudio.TestTools.UnitTesting;
using OOP_LB03_5;
using System;
using System.Security.Policy;


namespace Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void GetSum_ShouldReturnCorrectTotal()
        {
            // Arrange (Підготовка даних)
            // Створюємо масив "стеків купюр"
            BillStack[] bills = new BillStack[]
            {
                new BillStack(Nominal.TEN, 5),      // 10 * 5 = 50
                new BillStack(Nominal.ONE_HUNDRED, 2),  // 100 * 2 = 200
                new BillStack(Nominal.FIVE, 10)     // 5 * 10 = 50
            };
            // Очікувана сума: 50 + 200 + 50 = 300

            Money wallet = new Money(bills.Length);
            wallet.SetArray(bills);

            int expectedSum = 300;

            int actualSum = wallet.GetSum();

            Assert.AreEqual(expectedSum, actualSum, "Сума в гаманці порахована невірно.");
        }

        [TestMethod]
        public void OperatorPlus_ShouldCombineBillCounts()
        {
            // Arrange
            Money wallet1 = new Money(1);
            wallet1[0] = new BillStack(Nominal.TWENTY, 3); // 60 грн

            Money wallet2 = new Money(1);
            wallet2[0] = new BillStack(Nominal.TWENTY, 2); // 40 грн

            // Act
            Money result = wallet1 + wallet2;

            // Assert
            // Перевіряємо кількість купюр (3 + 2 = 5)
            Assert.AreEqual(5, result[0].count);
            // Перевіряємо загальну суму (60 + 40 = 100)
            Assert.AreEqual(100, result.GetSum());
        }
    }
}
