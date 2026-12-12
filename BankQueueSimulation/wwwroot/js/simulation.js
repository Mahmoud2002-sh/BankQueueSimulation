document.addEventListener("DOMContentLoaded", function () {

    const dataElement =
        document.getElementById("simulationData");

    if (!dataElement)
        return;

    const simulation = JSON.parse(
        dataElement.textContent
    );

    const customers = simulation.customers;
    const servers = simulation.servers;
    const totalRunTime = simulation.totalRunTime;

    let currentTime = 0;

    const get = id => document.getElementById(id);


    // ========================================
    // Create Customer Card
    // ========================================

    function createCustomer(customer, status, details = "") {

        const styles = {
            arrived: "border-primary bg-primary-subtle",
            waiting: "border-warning bg-warning-subtle",
            serving: "border-info bg-info-subtle",
            completed: "border-success bg-success-subtle"
        };

        return `
            <div class="card customer-card
                        ${styles[status]} shadow-sm">

                <div class="card-body text-center p-3">

                    <div class="customer-icon">
                        👤
                    </div>

                    <div class="fw-bold">
                        C${customer.id}
                    </div>

                    <small class="text-muted">
                        ${details}
                    </small>

                </div>

            </div>
        `;
    }


    // ========================================
    // Update Simulation Clock
    // ========================================

    function updateClock() {

        const hours = Math.floor(currentTime / 60);
        const minutes = currentTime % 60;

        get("simulationClock").textContent =
            `${String(hours).padStart(2, "0")}:` +
            `${String(minutes).padStart(2, "0")}`;

        get("simulationDuration").textContent =
            `Minute ${currentTime} of ${totalRunTime}`;

        const progress =
            totalRunTime > 0
                ? currentTime / totalRunTime * 100
                : 100;

        get("simulationProgress").style.width =
            `${progress}%`;

        get("simulationProgress").textContent =
            `${progress.toFixed(0)}%`;
    }


    // ========================================
    // Update Bank Entrance
    // ========================================

    function updateEntrance(arrivedCustomers) {

        const remaining =
            customers.length - arrivedCustomers.length;

        get("remainingCustomers").textContent =
            `${remaining} customers yet to arrive`;

        const newArrivals = customers.filter(c =>
            c.arrivalTime === currentTime
        );

        get("newArrivals").innerHTML =
            newArrivals.length === 0

                ? `
                    <div class="empty-state">
                        No new arrivals
                    </div>
                `

                : newArrivals.map(c =>
                    createCustomer(
                        c,
                        "arrived",
                        `Arrival: ${c.arrivalTime}`
                    )
                ).join("");
    }


    // ========================================
    // Update Waiting Queue
    // ========================================

    function updateQueue(waitingCustomers) {

        get("queueLength").textContent =
            waitingCustomers.length;

        get("waitingQueue").innerHTML =
            waitingCustomers.length === 0

                ? `
                    <div class="empty-state">
                        Queue is empty
                    </div>
                `

                : waitingCustomers.map(c =>
                    createCustomer(
                        c,
                        "waiting",
                        `Wait: ${currentTime - c.arrivalTime} min`
                    )
                ).join("");
    }


    // ========================================
    // Update Bank Servers
    // ========================================

    function updateServers(inServiceCustomers) {

        const activeCustomers = new Map(
            inServiceCustomers.map(c =>
                [c.serverId, c]
            )
        );

        get("busyServersCount").textContent =
            `${activeCustomers.size} / ${servers.length} Busy`;

        const container = get("serversContainer");

        // Responsive server columns

        container.className =
            servers.length === 1
                ? "row g-3 justify-content-center"
                : "row g-3";

        const columnClass =
            servers.length === 1
                ? "col-12 col-md-6"
                : servers.length === 2
                    ? "col-12 col-md-6"
                    : servers.length === 3
                        ? "col-12 col-md-6 col-lg-4"
                        : "col-12 col-md-6 col-lg-4 col-xl-3";


        container.innerHTML = servers.map(server => {

            const customer =
                activeCustomers.get(server.id);


            // ====================================
            // Idle Server
            // ====================================

            if (!customer) {

                return `
                    <div class="${columnClass}">

                        <div class="card server-card
                                    border-success shadow-sm h-100">

                            <div class="card-header
                                        bg-success text-white
                                        d-flex justify-content-between
                                        align-items-center">

                                <strong>
                                    Server ${server.id}
                                </strong>

                                <span class="badge bg-light text-success">
                                    Idle
                                </span>

                            </div>

                            <div class="card-body
                                        text-center
                                        d-flex flex-column
                                        justify-content-center">

                                <div class="server-icon">
                                    👨‍💼
                                </div>

                                <h5 class="mt-2">
                                    Bank Teller
                                </h5>

                                <hr>

                                <div class="card
                                            bg-success-subtle
                                            border-success">

                                    <div class="card-body
                                                text-center py-4">

                                        <div class="display-5
                                                    text-success">
                                            ✓
                                        </div>

                                        <h5 class="text-success">
                                            Available
                                        </h5>

                                        <small class="text-muted">
                                            Waiting for a customer
                                        </small>

                                    </div>

                                </div>

                            </div>

                        </div>

                    </div>
                `;
            }


            // ====================================
            // Busy Server
            // ====================================

            const remaining =
                customer.serviceEndTime - currentTime;

            const elapsed =
                currentTime - customer.serviceBeginTime;

            const progress =
                elapsed / customer.serviceTime * 100;

            return `
                <div class="${columnClass}">

                    <div class="card server-card
                                border-warning shadow-sm h-100">

                        <div class="card-header
                                    bg-warning text-dark
                                    d-flex justify-content-between
                                    align-items-center">

                            <strong>
                                Server ${server.id}
                            </strong>

                            <span class="badge bg-dark">
                                Busy
                            </span>

                        </div>

                        <div class="card-body text-center">

                            <div class="server-icon">
                                👨‍💼
                            </div>

                            <h5 class="mt-2">
                                Bank Teller
                            </h5>

                            <hr>

                            <!-- Current Customer -->

                            <div class="card bg-primary-subtle
                                        border-primary mb-3">

                                <div class="card-body">

                                    <div class="customer-icon">
                                        👤
                                    </div>

                                    <h5 class="fw-bold">
                                        Customer ${customer.id}
                                    </h5>

                                    <span class="badge bg-primary">
                                        In Service
                                    </span>

                                </div>

                            </div>

                            <!-- Service Information -->

                            <div class="d-flex
                                        justify-content-between
                                        mb-2">

                                <span>Arrival Time</span>

                                <strong>
                                    ${customer.arrivalTime}
                                </strong>

                            </div>

                            <div class="d-flex
                                        justify-content-between
                                        mb-2">

                                <span>Service Begins</span>

                                <strong>
                                    ${customer.serviceBeginTime}
                                </strong>

                            </div>

                            <div class="d-flex
                                        justify-content-between
                                        mb-2">

                                <span>Service Ends</span>

                                <strong>
                                    ${customer.serviceEndTime}
                                </strong>

                            </div>

                            <div class="d-flex
                                        justify-content-between
                                        mb-2">

                                <span>Service Duration</span>

                                <strong>
                                    ${customer.serviceTime} min
                                </strong>

                            </div>

                            <div class="d-flex
                                        justify-content-between
                                        mb-2">

                                <span>Waiting Time</span>

                                <strong>
                                    ${customer.waitingTime} min
                                </strong>

                            </div>

                            <!-- Service Progress -->

                            <div class="progress my-3"
                                 style="height: 22px">

                                <div class="progress-bar"
                                     style="width: ${progress}%">

                                    ${progress.toFixed(0)}%

                                </div>

                            </div>

                            <div class="alert alert-primary mb-0">

                                <strong>
                                    Remaining: ${remaining} min
                                </strong>

                            </div>

                        </div>

                    </div>

                </div>
            `;

        }).join("");
    }


    // ========================================
    // Update Completed Customers
    // ========================================

    function updateCompleted(completedCustomers) {

        get("completedCustomers").innerHTML =
            completedCustomers.length === 0

                ? `
                    <div class="empty-state">
                        No completed customers
                    </div>
                `

                : completedCustomers.map(c =>
                    createCustomer(
                        c,
                        "completed",
                        `End: ${c.serviceEndTime}`
                    )
                ).join("");
    }


    // ========================================
    // Current Minute Events
    // ========================================

    function updateEvents() {

        const events = [];


        // Service Completion

        customers
            .filter(c =>
                c.serviceEndTime === currentTime
            )
            .forEach(c => {

                events.push(`
                    <div class="alert alert-success mb-0">

                        ✓ Customer ${c.id} completed service
                        at Server ${c.serverId}.

                    </div>
                `);
            });


        // Customer Arrivals

        customers
            .filter(c =>
                c.arrivalTime === currentTime
            )
            .forEach(c => {

                events.push(`
                    <div class="alert alert-primary mb-0">

                        Customer ${c.id} arrived at the bank.

                    </div>
                `);

                if (c.serviceBeginTime > currentTime) {

                    events.push(`
                        <div class="alert alert-warning mb-0">

                            Customer ${c.id}
                            joined the waiting queue.

                        </div>
                    `);
                }
            });


        // Service Start

        customers
            .filter(c =>
                c.serviceBeginTime === currentTime
            )
            .forEach(c => {

                events.push(`
                    <div class="alert alert-info mb-0">

                        Customer ${c.id} started service
                        at Server ${c.serverId}.

                    </div>
                `);
            });


        get("simulationEvents").innerHTML =
            events.length === 0

                ? `
                    <div class="empty-state">
                        No events at this minute
                    </div>
                `

                : events.join("");
    }


    // ========================================
    // Update Status & Buttons
    // ========================================

    function updateStatus() {

        const completed =
            currentTime >= totalRunTime;

        get("nextMinute").disabled = completed;

        get("previousMinute").disabled =
            currentTime === 0;

        const status = get("simulationStatus");

        if (completed) {

            status.className =
                "alert alert-success text-center";

            status.textContent =
                "Simulation completed successfully.";

        } else {

            status.className =
                "alert alert-info text-center";

            status.textContent =
                `Current simulation minute: ${currentTime}`;
        }
    }


    // ========================================
    // Render Simulation
    // ========================================

    function renderSimulation() {

        const arrivedCustomers = customers.filter(c =>
            c.arrivalTime <= currentTime
        );

        const waitingCustomers = customers.filter(c =>
            c.arrivalTime <= currentTime &&
            c.serviceBeginTime > currentTime
        );

        const inServiceCustomers = customers.filter(c =>
            c.serviceBeginTime <= currentTime &&
            c.serviceEndTime > currentTime
        );

        const completedCustomers = customers.filter(c =>
            c.serviceEndTime <= currentTime
        );


        // Update Counters

        get("arrivedCount").textContent =
            arrivedCustomers.length;

        get("waitingCount").textContent =
            waitingCustomers.length;

        get("inServiceCount").textContent =
            inServiceCustomers.length;

        get("completedCount").textContent =
            completedCustomers.length;


        // Update UI

        updateClock();

        updateEntrance(arrivedCustomers);

        updateQueue(waitingCustomers);

        updateServers(inServiceCustomers);

        updateCompleted(completedCustomers);

        updateEvents();

        updateStatus();
    }


    // ========================================
    // Next Minute Button
    // ========================================

    get("nextMinute").addEventListener("click", function () {

        if (currentTime < totalRunTime) {

            currentTime++;

            renderSimulation();
        }
    });


    // ========================================
    // Previous Minute Button
    // ========================================

    get("previousMinute").addEventListener("click", function () {

        if (currentTime > 0) {

            currentTime--;

            renderSimulation();
        }
    });


    // ========================================
    // Reset Button
    // ========================================

    get("restartSimulation").addEventListener("click", function () {

        currentTime = 0;

        renderSimulation();
    });


    // Initial Render

    renderSimulation();

});