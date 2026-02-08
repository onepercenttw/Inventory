using Application.Common.Repositories;
using Application.Features.NumberSequenceManager;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.SeedManager.Systems
{
    public class BookstoreSetupSeeder
    {
        private readonly ICommandRepository<Product> _productRepository;
        private readonly ICommandRepository<ProductGroup> _productGroupRepository;
        private readonly ICommandRepository<UnitMeasure> _unitMeasureRepository;
        private readonly ICommandRepository<Warehouse> _warehouseRepository;
        private readonly ICommandRepository<InventoryTransaction> _transactionRepository;
        private readonly NumberSequenceService _numberSequenceService;
        private readonly IUnitOfWork _unitOfWork;

        public BookstoreSetupSeeder(
            ICommandRepository<Product> productRepository,
            ICommandRepository<ProductGroup> productGroupRepository,
            ICommandRepository<UnitMeasure> unitMeasureRepository,
            ICommandRepository<Warehouse> warehouseRepository,
            ICommandRepository<InventoryTransaction> transactionRepository,
            NumberSequenceService numberSequenceService,
            IUnitOfWork unitOfWork
        )
        {
            _productRepository = productRepository;
            _productGroupRepository = productGroupRepository;
            _unitMeasureRepository = unitMeasureRepository;
            _warehouseRepository = warehouseRepository;
            _transactionRepository = transactionRepository;
            _numberSequenceService = numberSequenceService;
            _unitOfWork = unitOfWork;
        }

        public async Task GenerateDataAsync()
        {
            if (await _productRepository.GetQuery().AnyAsync(x => x.ProductGroup != null && x.ProductGroup.Name == "Bookstore"))
            {
                return; // Already seeded
            }

            // 1. Ensure Product Group
            var bookstoreGroup = await _productGroupRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == "Bookstore");
            if (bookstoreGroup == null)
            {
                bookstoreGroup = new ProductGroup { Name = "Bookstore", Description = "Bookstore Products" };
                await _productGroupRepository.CreateAsync(bookstoreGroup);
                await _unitOfWork.SaveAsync();
            }
            var bookstoreGroupId = bookstoreGroup.Id;

            // 2. Ensure Unit Measure
            var unitMeasure = await _unitMeasureRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == "unit");
            if (unitMeasure == null)
            {
                unitMeasure = new UnitMeasure { Name = "unit" };
                await _unitMeasureRepository.CreateAsync(unitMeasure);
                await _unitOfWork.SaveAsync();
            }

            // 3. Ensure Main Warehouse
            var whMain = await _warehouseRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == "WH-MAIN");
            var whAdjustment = await _warehouseRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == "Adjustment");

            // 4. Products defined here
            var products = new List<(Product p, double initialStock)>
            {
                (new Product { Name = "第一冊生活常規 新生紅", UnitPrice = 2350.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 28.0),
                (new Product { Name = "第一冊生活常規 海洋藍", UnitPrice = 2350.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 7.0),
                (new Product { Name = "第二冊蒙式衣物 葡萄紫", UnitPrice = 2350.0, SafetyStock = 4.0, ProductGroupId = bookstoreGroupId }, 29.0),
                (new Product { Name = "第二冊蒙式衣物 軍艦綠", UnitPrice = 2350.0, SafetyStock = 4.0, ProductGroupId = bookstoreGroupId }, 10.0),
                (new Product { Name = "第三冊星空宇宙探索", UnitPrice = 3150.0, SafetyStock = 4.0, ProductGroupId = bookstoreGroupId }, 3.0),
                (new Product { Name = "第四冊馬戲團 火焰紅", UnitPrice = 2350.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 4.0),
                (new Product { Name = "第五冊美味料理 淺藍", UnitPrice = 1950.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 1.0),
                (new Product { Name = "第五冊美味料理 淺粉", UnitPrice = 1950.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 8.0),
                (new Product { Name = "第六冊童話故事 小馬紫", UnitPrice = 2100.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "特別冊 公主", UnitPrice = 2650.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "特別冊 海龜", UnitPrice = 2650.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 13.0),
                (new Product { Name = "特別冊 農場", UnitPrice = 2650.0, SafetyStock = 32.0, ProductGroupId = bookstoreGroupId }, 64.0),
                (new Product { Name = "動物冊 北歐森林", UnitPrice = 2050.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 1.0),
                (new Product { Name = "動物冊 柴犬", UnitPrice = 2050.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "動物冊 小貓篇", UnitPrice = 2050.0, SafetyStock = 8.0, ProductGroupId = bookstoreGroupId }, 7.0),
                (new Product { Name = "聯名冊 T-Rex恐龍", UnitPrice = 2750.0, SafetyStock = 4.0, ProductGroupId = bookstoreGroupId }, 2.0),
                (new Product { Name = "聯名冊 Baby Shark 黃色", UnitPrice = 2650.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 38.0),
                (new Product { Name = "聯名冊 Baby Shark 藍色", UnitPrice = 2650.0, SafetyStock = 8.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "聯名冊 Baby Shark粉色", UnitPrice = 2650.0, SafetyStock = 6.0, ProductGroupId = bookstoreGroupId }, 6.0),
                (new Product { Name = "特別冊 好餓的毛毛蟲", UnitPrice = 2650.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 2.0),
                (new Product { Name = "Hello Kitty 藍色", UnitPrice = 2750.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 5.0),
                (new Product { Name = "聯名冊 Keroppi青蛙", UnitPrice = 2650.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 90.0),
                (new Product { Name = "SH-形狀啟蒙篇", UnitPrice = 580.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 46.0),
                (new Product { Name = "SH-綜合水果第一篇（西瓜）", UnitPrice = 580.0, SafetyStock = 8.0, ProductGroupId = bookstoreGroupId }, 11.0),
                (new Product { Name = "SH-綜合水果第二篇（草莓）", UnitPrice = 580.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 57.0),
                (new Product { Name = "SH-蔬果篇", UnitPrice = 580.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "SH-農場篇", UnitPrice = 580.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 25.0),
                (new Product { Name = "SH-野生動物篇", UnitPrice = 580.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 22.0),
                (new Product { Name = "SH-熱帶動物篇", UnitPrice = 580.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 21.0),
                (new Product { Name = "SH-海洋動物篇", UnitPrice = 580.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 29.0),
                (new Product { Name = "SH-鳥類動物", UnitPrice = 580.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 59.0),
                (new Product { Name = "SH-寵物篇", UnitPrice = 580.0, SafetyStock = 12.0, ProductGroupId = bookstoreGroupId }, 6.0),
                (new Product { Name = "Sh-毛毛蟲篇", UnitPrice = 580.0, SafetyStock = 20.0, ProductGroupId = bookstoreGroupId }, 0.0),
                (new Product { Name = "第一階段-動物好朋友", UnitPrice = 580.0, SafetyStock = 40.0, ProductGroupId = bookstoreGroupId }, 797.0),
                (new Product { Name = "第二階段-四季變化", UnitPrice = 580.0, SafetyStock = 40.0, ProductGroupId = bookstoreGroupId }, 822.0),
                (new Product { Name = "第三階段-救火小英雄", UnitPrice = 580.0, SafetyStock = 40.0, ProductGroupId = bookstoreGroupId }, 818.0),
                (new Product { Name = "第四階段-FUN玩遊樂園", UnitPrice = 580.0, SafetyStock = 40.0, ProductGroupId = bookstoreGroupId }, 811.0),
                (new Product { Name = "第五階段-海洋宇宙", UnitPrice = 580.0, SafetyStock = 40.0, ProductGroupId = bookstoreGroupId }, 841.0),
                (new Product { Name = "Baby shark 洗澡書", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 199.0),
                (new Product { Name = "Trex 洗澡書", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 99.0),
                (new Product { Name = "海洋洗澡書", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 100.0),
                (new Product { Name = "Kerokerokero洗澡書", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 100.0),
                (new Product { Name = "Baby shark泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 300.0),
                (new Product { Name = "Car city 泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 200.0),
                (new Product { Name = "農場泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 100.0),
                (new Product { Name = "好餓的毛毛蟲 泡棉貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 200.0),
                (new Product { Name = "Kerokerokero泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 100.0),
                (new Product { Name = "Hello Kitty泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 98.0),
                (new Product { Name = "Trex 泡綿貼紙", UnitPrice = 0.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 200.0),
                (new Product { Name = "紫外線燈", UnitPrice = 3400.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 21.0),
                (new Product { Name = "寶寶音樂練習馬桶 海軍藍", UnitPrice = 1450.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 10.0),
                (new Product { Name = "寶寶音樂練習馬桶 粉色", UnitPrice = 1450.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 1.0),
                (new Product { Name = "三折抗菌隔音地墊 1200*2000cm", UnitPrice = 9800.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 2.0),
                (new Product { Name = "三折抗菌隔音地墊 1400*2400cm", UnitPrice = 12360.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 2.0),
                (new Product { Name = "三折抗菌隔音地墊1400*2800cm", UnitPrice = 13600.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 9.0),
                (new Product { Name = "大寶寶收納櫃 灰", UnitPrice = 6500.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 2.0),
                (new Product { Name = "大寶寶收納櫃 粉", UnitPrice = 6500.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 3.0),
                (new Product { Name = "鎮瀾宮禮盒", UnitPrice = 2680.0, SafetyStock = 0.0, ProductGroupId = bookstoreGroupId }, 5.0)
            };

            foreach (var item in products)
            {
                var product = item.p;
                product.Number = _numberSequenceService.GenerateNumber(nameof(Product), "", "BK");
                product.UnitMeasureId = unitMeasure.Id;
                product.Physical = true;

                await _productRepository.CreateAsync(product);
                await _unitOfWork.SaveAsync(); // Save to get ID

                if (item.initialStock > 0 && whMain != null && whAdjustment != null)
                {
                    // Create Inventory Transaction (Initial Stock)
                    var transId = Guid.NewGuid().ToString();
                    var trans = new InventoryTransaction
                    {
                        ModuleId = product.Id, // Link to product for initial stock
                        ModuleName = "InitialStock",
                        ModuleNumber = "INIT-" + product.Number,
                        MovementDate = DateTime.UtcNow,
                        Status = InventoryTransactionStatus.Confirmed,
                        ProductId = product.Id,
                        WarehouseId = whMain.Id,
                        Stock = item.initialStock
                    };
                    await _transactionRepository.CreateAsync(trans);

                    // Offset transaction from Adjustment warehouse
                    var offsetTrans = new InventoryTransaction
                    {
                        ModuleId = product.Id,
                        ModuleName = "InitialStock",
                        ModuleNumber = "INIT-" + product.Number,
                        MovementDate = DateTime.UtcNow,
                        Status = InventoryTransactionStatus.Confirmed,
                        ProductId = product.Id,
                        WarehouseId = whAdjustment.Id,
                        Stock = -item.initialStock
                    };
                    await _transactionRepository.CreateAsync(offsetTrans);
                }
            }

            await _unitOfWork.SaveAsync();
        }
    }
}
