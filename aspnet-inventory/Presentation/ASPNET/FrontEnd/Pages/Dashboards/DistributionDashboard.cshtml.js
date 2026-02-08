const App = {
    setup() {
        const state = Vue.reactive({
            mainData: [],
            totalPhysical: 0,
            totalReserved: 0,
            totalSafety: 0,
            totalAvailable: 0
        });

        const mainGridRef = Vue.ref(null);

        const services = {
            getMainData: async () => {
                try {
                    const response = await AxiosManager.get('/InventoryTransaction/GetInventoryStockList', {});
                    return response;
                } catch (error) {
                    throw error;
                }
            },
        };

        const methods = {
            populateMainData: async () => {
                const response = await services.getMainData();
                const data = response?.data?.content?.data || [];
                state.mainData = data.map(item => ({
                    ...item,
                    createdAtUtc: new Date(item.createdAtUtc)
                }));

                // Calculate totals
                state.totalPhysical = state.mainData.reduce((sum, i) => sum + (i.stock || 0), 0);
                state.totalReserved = state.mainData.reduce((sum, i) => sum + (i.reservedStock || 0), 0);
                state.totalSafety = state.mainData.reduce((sum, i) => sum + (i.safetyStock || 0), 0);
                state.totalAvailable = state.mainData.reduce((sum, i) => sum + (i.availableStock || 0), 0);
            }
        };

        Vue.onMounted(async () => {
            try {
                await SecurityManager.authorizePage(['Dashboards']);
                await SecurityManager.validateToken();

                await methods.populateMainData();
                await mainGrid.create(state.mainData);

            } catch (e) {
                console.error('page init error:', e);
            }
        });

        const mainGrid = {
            obj: null,
            create: async (dataSource) => {
                mainGrid.obj = new ej.grids.Grid({
                    height: '400px',
                    dataSource: dataSource,
                    allowFiltering: true,
                    allowSorting: true,
                    allowResizing: true,
                    allowPaging: true,
                    allowSelection: false,
                    gridLines: 'Horizontal',
                    pageSettings: { pageSize: 20 },
                    filterSettings: { type: 'Menu' },
                    columns: [
                        { field: 'productNumber', headerText: 'ISBN/Number', width: 150, textAlign: 'Left' },
                        { field: 'productName', headerText: 'Book Title', width: 250, textAlign: 'Left', customAttributes: { class: 'fw-bold text-dark' } },
                        { field: 'warehouseName', headerText: 'Location', width: 140 },
                        { field: 'stock', headerText: 'Physical', width: 120, format: 'N0', textAlign: 'Right' },
                        { field: 'safetyStock', headerText: 'Safety Buffer', width: 120, format: 'N0', textAlign: 'Right', customAttributes: { class: 'text-danger' } },
                        { field: 'reservedStock', headerText: 'Reserved', width: 120, format: 'N0', textAlign: 'Right', customAttributes: { class: 'text-warning' } },
                        {
                            field: 'availableStock', headerText: 'Available', width: 140, format: 'N0', textAlign: 'Right',
                            customAttributes: { class: 'fw-bold text-primary font-size-lg' }
                        }
                    ],
                    queryCellInfo: (args) => {
                        if (args.column.field === 'availableStock') {
                            if (args.data.availableStock <= 0) {
                                args.cell.classList.add('bg-danger-subtle');
                            }
                        }
                    }
                });

                mainGrid.obj.appendTo(mainGridRef.value);
            }
        };

        return {
            mainGridRef,
            ...Vue.toRefs(state),
            methods
        };
    }
};

Vue.createApp(App).mount('#app');
