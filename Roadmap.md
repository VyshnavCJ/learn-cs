# Backend developer roadmap

---

**BEFORE YOU APPLY**

## 1. C# language

The base for every other stage. Interviewers start here.

### OOP, types and memory (Must)

**What to study**

- [ ] **Value vs reference types:** struct and int are copied; class objects are shared by reference. Know what happens when you pass each to a method.
- [ ] **Stack, heap and garbage collection:** Short-lived objects die in generation 0; long-lived ones move to 1 and 2.
- [ ] **IDisposable and using:** Release files, connections and streams on time. The garbage collector does not do this for you quickly.
- [ ] **Interface vs abstract class:** An interface is a contract; an abstract class can also share state and code.
- [ ] **virtual, override, new, sealed:** Know which method runs when a base-class variable holds a child object.
- [ ] **class, struct, record:** Records compare by value and suit DTOs.
- [ ] **string is immutable:** Use StringBuilder when you join text in a loop.
- [ ] **Nullable reference types, ?. and ??:** How to avoid NullReferenceException.

**Interview questions**

- What is boxing, and why does it cost time?
- When would you choose a record over a class?
- What is the difference between Dispose and a finalizer?

**Enough when:** You can predict the output of small code snippets that use inheritance and references.

### Collections, generics and LINQ (Must)

**What to study**

- [ ] **List, Dictionary, HashSet, Queue, Stack:** Know the Big O of add, find and remove for each.
- [ ] **How Dictionary works:** Hash code, buckets, collisions, and why you override Equals and GetHashCode together.
- [ ] **Generics and constraints:** Write `List<T>`-style code; use where T : class or an interface.
- [ ] **IEnumerable vs IQueryable:** IEnumerable filters in memory; IQueryable is translated to SQL.
- [ ] **Deferred execution:** A LINQ query runs when you loop over it or call ToList, not when you write it.
- [ ] **Core LINQ methods:** Where, Select, SelectMany, GroupBy, Join, OrderBy, Any, FirstOrDefault.

**What to do**

- [ ] Solve 15 small LINQ exercises (group, join, top N, remove duplicates)

**Interview questions**

- What happens if you loop over the same LINQ query twice?
- First vs Single vs FirstOrDefault?

**Enough when:** You can write a GroupBy with a count without looking it up.

### Delegates, events and exceptions (Must)

**What to study**

- [ ] **Delegate, Func, Action, Predicate:** A variable that holds a method.
- [ ] **Lambdas and closures:** A lambda captures the variable, not its value at that moment.
- [ ] **Events:** A delegate that only its owner can raise. Unsubscribe to avoid memory leaks.
- [ ] **throw vs throw ex:** throw keeps the original stack trace; throw ex resets it.
- [ ] **When to catch:** Catch only what you can handle; let global middleware handle the rest.

**Interview questions**

- What is the difference between a delegate and an event?
- How can an event cause a memory leak?

**Enough when:** You can write a small publisher and subscriber from memory.

### Async and threading (Must)

**What to study**

- [ ] **What await does:** It frees the thread while waiting for I/O and continues later.
- [ ] **Task vs Thread:** A Task is a unit of work; a Thread is an operating system resource.
- [ ] **I/O work vs CPU work:** Use async for database and HTTP calls; use Task.Run for heavy calculation in desktop apps.
- [ ] **Task.WhenAll:** Run independent calls together instead of one by one.
- [ ] **CancellationToken:** Pass it down so work stops when the client leaves.
- [ ] **Common mistakes:** async void, .Result and .Wait can hide errors or cause deadlocks.
- [ ] **lock vs SemaphoreSlim:** You cannot await inside a lock; SemaphoreSlim has WaitAsync.
- [ ] **Race conditions and Interlocked:** Why counter++ is not safe across threads.

**What to do**

- [ ] Call 3 APIs in sequence, then with Task.WhenAll, and compare the time

**Interview questions**

- Does async make one request faster? (No, it lets the server handle more requests.)
- Why is async void dangerous?

**Enough when:** You can explain what the thread is doing before, during and after an await.

## 2. ASP.NET Core Web API

Your main skill for the job. Go deep here.

### MVC, forms and validation (Good)

**What to study**

- [ ] **Model, View, Controller:** What each part is responsible for.
- [ ] **Routing and model binding:** How form, route and query values become C# parameters.
- [ ] **Validation:** Data annotations, ModelState, and why server validation is always needed.
- [ ] **Anti-forgery token:** Protects forms from CSRF.

**What to do**

- [x] Build an ASP.NET Core MVC app with forms and validation

**Interview questions**

- What is the difference between MVC and Web API?

**Enough when:** Finished. Only review the questions before interviews.

### Minimal APIs (Good)

**What to study**

- [ ] **MapGet, MapPost, MapGroup:** Endpoints without controllers.
- [ ] **TypedResults:** Return clear status codes and types.
- [ ] **Minimal API or controllers:** Minimal suits small services; controllers help organize larger ones.

**What to do**

- [x] Create CRUD routes with Minimal APIs

**Interview questions**

- When would you choose Minimal APIs over controllers?

**Enough when:** Finished. Only review the questions before interviews.

### Dependency injection (Must)

**What to study**

- [ ] **Transient, Scoped, Singleton:** New each time, one per request, one for the whole app.
- [ ] **Captive dependency:** A singleton must not hold a scoped service such as DbContext.
- [ ] **Why DI helps:** Loose coupling and easy testing with fakes.
- [ ] **Options pattern:** Read settings into a typed class with IOptions.

**What to do**

- [x] Register services and compare dependency injection lifetimes

**Interview questions**

- Which lifetime does DbContext use by default, and why?
- What happens if you inject a scoped service into a singleton?

**Enough when:** Finished. Make sure you can explain the captive dependency problem.

### Controllers, REST and middleware (Must)

**What to study**

- [ ] **Request pipeline:** A request passes through middleware in order and the response comes back in reverse.
- [ ] **Middleware order:** Exception handling first; authentication before authorization.
- [ ] **HTTP methods:** GET, POST, PUT, PATCH, DELETE, and which are idempotent.
- [ ] **Status codes:** 200, 201, 204, 400, 401, 403, 404, 409, 422, 429, 500.
- [ ] **DTOs:** Never return database entities directly.
- [ ] **Global error handling:** One error format with ProblemDetails; do not leak stack traces.
- [ ] **Pagination, filtering, sorting:** Limit every list endpoint.
- [ ] **Filters vs middleware:** Filters run inside MVC and know the action; middleware does not.
- [ ] **Versioning, CORS, rate limiting:** Know what each solves and how to turn it on.
- [ ] **IHttpClientFactory:** Avoids socket exhaustion when calling other APIs.

**What to do**

- [ ] Build a controller-based Web API with error middleware

**Interview questions**

- What happens from the request arriving to the response leaving?
- PUT vs PATCH vs POST?
- How do you handle errors in one place?

**Enough when:** You can build a clean CRUD API with paging and one error format without a tutorial.

### Authentication and security (Must)

**What to study**

- [ ] **Authentication vs authorization:** Who you are vs what you may do. 401 vs 403.
- [ ] **JWT structure:** Header, payload, signature. It is signed, not encrypted, so put no secrets in it.
- [ ] **Access and refresh tokens:** Short-lived access token; refresh token stored safely and rotated.
- [ ] **Roles, claims, policies:** Roles are simple; policies express detailed rules.
- [ ] **Password hashing:** Slow, salted hashing (ASP.NET Core Identity does this). Never plain SHA-256.
- [ ] **OAuth 2.0 and OpenID Connect:** OAuth gives access; OIDC adds login. Understand the flow at a high level.
- [ ] **Common attacks:** SQL injection, XSS, CSRF, and accessing another user's record by changing an ID.

**What to do**

- [ ] Add authentication and test role-based access

**Interview questions**

- How do you log out a user when JWTs are stateless?
- Where should a browser app keep its tokens, and what is the risk of each choice?

**Enough when:** You can draw the login flow and explain each token check.

### Architecture and caching (Must)

**What to study**

- [ ] **Layers:** Controller, service, data access. Keep business rules out of controllers.
- [ ] **Clean Architecture:** Domain and application do not depend on infrastructure.
- [ ] **Repository pattern:** Know the argument for it, and why EF Core may already be enough.
- [ ] **Memory cache vs distributed cache:** Memory is per server; Redis is shared.
- [ ] **Background services:** IHostedService and BackgroundService for work outside a request.
- [ ] **Scaling:** Vertical vs horizontal, and why the API should be stateless.

**What to do**

- [ ] Sketch the client, API and database and explain one scaling limit

**Interview questions**

- What would break first if your traffic grew 10 times?

**Enough when:** You can explain your project in 3 minutes with a simple drawing.

## 3. SQL and EF Core

Almost every backend interview has a SQL question.

### SQL queries (Must)

**What to study**

- [ ] **Joins:** INNER, LEFT, RIGHT, FULL, and self join.
- [ ] **GROUP BY and HAVING:** WHERE filters rows; HAVING filters groups.
- [ ] **Subqueries and CTEs:** Break a hard query into readable steps.
- [ ] **Window functions:** ROW_NUMBER, RANK, DENSE_RANK, LAG with PARTITION BY.
- [ ] **NULL behaviour:** NULL = NULL is not true; use IS NULL.
- [ ] **Keys and constraints:** Primary, foreign, unique, check.

**What to do**

- [ ] Write 20 SQL queries by hand, including second-highest salary, duplicates and top N per group

**Interview questions**

- DELETE vs TRUNCATE vs DROP?
- RANK vs DENSE_RANK vs ROW_NUMBER?

**Enough when:** You can solve medium SQL problems without running the query first.

### Schema, indexes and query plans (Must)

**What to study**

- [ ] **Normalization:** 1NF, 2NF, 3NF, and when to denormalize for reading speed.
- [ ] **B-tree index:** Fast lookup and sorting, but slower writes and more storage.
- [ ] **Clustered vs non-clustered:** In SQL Server, the clustered index is the table's own order.
- [ ] **Composite index order:** An index on (A, B) helps A, or A and B, but usually not B alone.
- [ ] **Covering index:** The query is answered from the index without reading the table.
- [ ] **Query plan:** Spot a scan vs a seek, and the most expensive step.
- [ ] **Why an index is ignored:** Function on the column, leading % in LIKE, low selectivity.

**What to do**

- [ ] DBMS — normalize a schema and analyze a query plan using indexes

**Interview questions**

- A query is slow. What do you check first?
- Why not add an index to every column?

**Enough when:** You can make a slow query fast and show the plan before and after.

### Transactions and isolation (Must)

**What to study**

- [ ] **ACID:** Atomicity, Consistency, Isolation, Durability, with a bank transfer example.
- [ ] **Read problems:** Dirty read, non-repeatable read, phantom read, lost update.
- [ ] **Isolation levels:** Read Uncommitted, Read Committed, Repeatable Read, Serializable, Snapshot.
- [ ] **Optimistic vs pessimistic locking:** Check a version on save, or lock the row first.
- [ ] **Database deadlock:** Two transactions wait for each other; keep them short and lock in the same order.

**What to do**

- [ ] Transactions — reproduce isolation anomalies and explain ACID

**Interview questions**

- Two users buy the last ticket at the same time. How do you prevent it?

**Enough when:** You can match each isolation level to the problems it prevents.

### EF Core (Must)

**What to study**

- [ ] **DbContext and change tracking:** How EF knows what to save.
- [ ] **Migrations:** Create, apply and review the generated SQL.
- [ ] **Relationships:** One-to-one, one-to-many, many-to-many.
- [ ] **Loading:** Include (eager), explicit and lazy loading.
- [ ] **N+1 problem:** One query for the list, then one more per row. Fix with Include or a projection.
- [ ] **AsNoTracking:** Faster for read-only queries.
- [ ] **Projection:** Select only the columns you need into a DTO.
- [ ] **Concurrency token:** A rowversion column detects conflicting updates.

**What to do**

- [ ] Store messages with EF Core and paginate history

**Interview questions**

- How do you find and fix an N+1 query?
- Offset or cursor pagination for chat history, and why?

**Enough when:** You can read the SQL EF generates and explain it.

### NoSQL basics (Good)

**What to study**

- [ ] **Types:** Document, key-value, column, graph.
- [ ] **SQL or NoSQL:** Relations and transactions vs flexible schema and easy scale-out.
- [ ] **CAP theorem:** During a network split, choose consistency or availability.
- [ ] **Eventual consistency:** Replicas agree after a delay.

**Interview questions**

- When would you not use a relational database?

**Enough when:** Know when to choose it. You don't need a project.

## 4. Testing, Docker and deployment

Shows that you can deliver working software, not only write code.

### Testing (Must)

**What to study**

- [ ] **Unit, integration, end-to-end:** What each covers and its cost.
- [ ] **Arrange, Act, Assert:** One behaviour per test, with a clear name.
- [ ] **xUnit:** Fact, Theory and InlineData.
- [ ] **Mock, stub, fake:** Mock external dependencies, not your own logic.
- [ ] **WebApplicationFactory:** Run the real API in memory for integration tests.
- [ ] **What to test:** Business rules, edge cases, errors and permissions.

**What to do**

- [ ] Write unit and integration tests for your API

**Interview questions**

- What makes code hard to test?

**Enough when:** Your API's main rules and permission checks have tests.

### Docker (Must)

**What to study**

- [ ] **Image vs container:** The image is the template; the container is the running copy.
- [ ] **Dockerfile:** FROM, WORKDIR, COPY, RUN, EXPOSE, ENTRYPOINT.
- [ ] **Layers and cache:** Copy the project file and restore before copying the code.
- [ ] **Multi-stage build:** Build with the SDK, run on the smaller runtime image.
- [ ] **Volumes, networks, ports:** Keep data, and connect containers by service name.
- [ ] **Docker Compose:** Start the API, database and Redis together.
- [ ] **Environment variables:** Never put secrets in the image.

**What to do**

- [ ] Containerize the API with Docker

**Interview questions**

- Container vs virtual machine?
- Why is your image large, and how do you reduce it?

**Enough when:** Someone else can run your project with one command. Kubernetes can wait: know only what a pod, deployment and service are.

### Azure (Good)

**What to study**

- [ ] **App Service:** The simplest place to host an API.
- [ ] **Azure SQL:** Managed database, connection strings, firewall rules.
- [ ] **Key Vault and managed identity:** Keep secrets out of code and config files.
- [ ] **Application Insights:** Logs, failed requests and slow calls.
- [ ] **Cost:** Use a free or small tier and set a budget alert.

**What to do**

- [ ] Deploy to Azure and inspect logs

**Interview questions**

- How do you manage settings for development and production?

**Enough when:** Your API is live and you can find one failed request in the logs.

### Git and CI/CD (Must)

**What to study**

- [ ] **Git basics:** Branch, merge, rebase, resolve conflicts, revert vs reset.
- [ ] **Pull requests:** Small changes with a clear description.
- [ ] **CI:** Build and test on every push.
- [ ] **CD:** Deploy automatically after tests pass.
- [ ] **GitHub Actions:** Workflow, job, step, trigger, secret.

**What to do**

- [ ] Add a GitHub Actions workflow that builds and tests your API

**Interview questions**

- merge vs rebase?
- How do you roll back a bad release?

**Enough when:** A failing test blocks your deployment.

## 5. DSA · Data structures and algorithms

Learn the pattern, not the solution. Use NeetCode 150.

### Big O (Must)

**What to study**

- [ ] **Common costs:** O(1), O(log n), O(n), O(n log n), O(n²), O(2ⁿ).
- [ ] **Space complexity:** Include the recursion stack.
- [ ] **Amortized cost:** Why adding to a List is O(1) on average.

**What to do**

- [ ] Analyze time and space complexity with Big O

**Enough when:** You state both costs for every problem you solve.

### Arrays, strings and hash maps (Must)

**What to study**

- [ ] **Hash map lookup:** Use memory to avoid a second loop (Two Sum).
- [ ] **Frequency counting:** Anagrams, duplicates, top K.
- [ ] **Two pointers:** Sorted pairs, palindromes, container problems.
- [ ] **Sliding window:** Longest or shortest part of an array that meets a rule.
- [ ] **Prefix sum:** Fast range sums and subarray sum equals K.

**What to do**

- [ ] Solve array and string problems using hash maps, two pointers and sliding windows

**Interview questions**

- How do you know a problem needs a sliding window?

**Enough when:** You can recognize which of these patterns fits before coding.

### Linked lists, stacks and queues (Must)

**What to study**

- [ ] **Reverse a list:** Iterative version from memory.
- [ ] **Fast and slow pointers:** Find a cycle or the middle.
- [ ] **Dummy node:** Makes insert and merge simpler.
- [ ] **Stack:** Valid parentheses and undo.
- [ ] **Monotonic stack:** Next greater element, daily temperatures.

**What to do**

- [ ] Implement linked lists, stacks and queues

**Enough when:** You can reverse a list and detect a cycle without help.

### Sorting and binary search (Must)

**What to study**

- [ ] **Merge sort and quicksort:** How they work, average and worst cost, stability.
- [ ] **Binary search boundaries:** left <= right, and how to avoid an endless loop.
- [ ] **First and last position:** Search for the edge, not only the value.
- [ ] **Search on the answer:** Koko Eating Bananas type problems.

**What to do**

- [ ] Practice sorting and binary search with boundary cases

**Enough when:** You can write binary search correctly on the first try.

### Trees and heaps (Must)

**What to study**

- [ ] **DFS orders:** Preorder, inorder, postorder.
- [ ] **BFS:** Level order with a queue.
- [ ] **BST property:** Inorder gives sorted values.
- [ ] **Recursion on trees:** Decide what each call returns: height, balance, diameter.
- [ ] **Heap:** Top K with a heap of size K; PriorityQueue in C#.
- [ ] **Trie:** Prefix search. Learn the basic version.

**What to do**

- [ ] Traverse trees and use heaps for top-K problems

**Enough when:** You can solve depth, validate BST and lowest common ancestor.

### Graphs (Must)

**What to study**

- [ ] **Representation:** Adjacency list vs matrix.
- [ ] **BFS:** Shortest path when all edges cost the same.
- [ ] **DFS:** Connected parts and islands.
- [ ] **Visited set:** Prevents endless loops.
- [ ] **Topological sort:** Course order and dependencies.
- [ ] **Dijkstra and union-find:** Know when they are used; practise one problem each.

**What to do**

- [ ] Solve graph problems with BFS, DFS and topological sorting

**Enough when:** You can solve Number of Islands and Course Schedule.

### Recursion, backtracking and greedy (Good)

**What to study**

- [ ] **Base case and stack:** What stops the recursion.
- [ ] **Backtracking template:** Choose, explore, undo.
- [ ] **Subsets, permutations, combinations:** The three common shapes.
- [ ] **Greedy:** Intervals and jump game; explain why the local choice is safe.

**What to do**

- [ ] Practice recursion, backtracking and greedy algorithms

**Enough when:** You can write Subsets from the template.

### Dynamic programming (Good)

**What to study**

- [ ] **State:** Say in one sentence what dp[i] means.
- [ ] **Transition:** How the answer uses smaller answers.
- [ ] **Memoization vs tabulation:** Top-down with a cache, or bottom-up with a table.
- [ ] **Common problems:** Climbing Stairs, House Robber, Coin Change, Longest Common Subsequence.

**What to do**

- [ ] Solve dynamic programming problems with memoization and tabulation

**Enough when:** Easy and medium problems are enough for most backend roles. Leave the hard ones.

### Timed practice (Must)

**What to study**

- [ ] **Talk while you code:** Repeat the problem, ask about limits, give the simple solution first.
- [ ] **Test by hand:** Empty input, one item, duplicates, large input.
- [ ] **Mistake list:** One line per failed problem: the pattern and what you missed.
- [ ] **Repeat:** Solve failed problems again after a few days, without hints.

**What to do**

- [ ] Start with NeetCode 150. Solve problems by topic, explain complexity and retry missed problems without hints.
- [ ] Complete a timed coding interview and revisit missed problems

**Enough when:** You finish a medium problem in about 30 minutes while explaining it.

## 6. LLD & HLD interviews

LLD is about classes; HLD is about whole systems.

### SOLID (Must)

**What to study**

- [ ] **Single Responsibility:** One reason to change.
- [ ] **Open/Closed:** Add behaviour without editing old code.
- [ ] **Liskov Substitution:** A child must work wherever the parent is expected.
- [ ] **Interface Segregation:** Small interfaces instead of one large one.
- [ ] **Dependency Inversion:** Depend on interfaces, not concrete classes.

**Interview questions**

- Show one place in your project that follows, or breaks, SOLID.

**Enough when:** You have one example from your own code for each letter.

### Design patterns (Must)

**What to study**

- [ ] **Strategy:** Swap an algorithm, such as payment or pricing type.
- [ ] **Factory:** Create the right object without new everywhere.
- [ ] **Observer:** Notify many listeners when something changes.
- [ ] **Singleton:** One instance; know its testing problems and the DI alternative.
- [ ] **Decorator:** Add logging or caching around a class.
- [ ] **Builder and Adapter:** Know the purpose and one example.

**What to do**

- [ ] Review SOLID and implement Strategy, Factory and Observer in C#

**Interview questions**

- Strategy vs Factory?

**Enough when:** You can name the problem each pattern solves.

### LLD practice (Must)

**What to study**

- [ ] **Order of work:** Requirements, entities, relationships, interfaces, methods, edge cases.
- [ ] **Relationships:** Association, aggregation, composition, inheritance.
- [ ] **Composition over inheritance:** More flexible when requirements change.
- [ ] **Thread safety:** Ask what happens when two users act at once.
- [ ] **Common problems:** Parking lot, elevator, Splitwise, BookMyShow, LRU cache, rate limiter.

**What to do**

- [ ] After DSA, study low-level design with Argon Mitta and GitHub resources. Sketch a class diagram and explain the design choices.
- [ ] Model a notification service with interfaces, class diagrams and tests
- [ ] Practice a timed LLD interview and revise the design

**Interview questions**

- How would your design change if a new type is added?

**Enough when:** You can design a parking lot in 45 minutes with working classes.

### HLD building blocks (Must)

**What to study**

- [ ] **Load balancer:** Spreads traffic and removes unhealthy servers.
- [ ] **Caching:** Cache-aside, TTL, invalidation, eviction.
- [ ] **Replication:** Read copies, and replication lag.
- [ ] **Sharding:** Split data by key; avoid hot shards.
- [ ] **Message queue:** Move slow work out of the request.
- [ ] **CDN:** Serve static files near users.
- [ ] **Rate limiting:** Token bucket and sliding window.
- [ ] **Consistency vs availability:** Give an example of each choice.
- [ ] **Latency words:** Throughput, p95, p99, single point of failure.

**Interview questions**

- How does the system behave when the cache goes down?

**Enough when:** You can explain when to add each block, and when not to.

### HLD practice (Must)

**What to study**

- [ ] **Order of work:** Requirements, estimates, API, data model, diagram, bottlenecks, trade-offs.
- [ ] **Quick estimates:** Requests per second, storage per year, read/write ratio.
- [ ] **ID generation:** Counter with Base62, random, or Snowflake-style IDs.
- [ ] **Trade-offs:** Say what you gain and what you lose with every choice.

**What to do**

- [ ] Gather requirements and estimate traffic for a URL shortener
- [ ] Define APIs, schema, indexes and cache policy for short links
- [ ] Design notification queues, retries and duplicate prevention
- [ ] Redesign your chat system for multiple regions and explain trade-offs
- [ ] Practice a timed HLD interview and record feedback
- [ ] Prepare behavioral stories from project decisions and track applications

**Interview questions**

- 301 or 302 redirect for a URL shortener, and why?

**Enough when:** You can design a URL shortener, notification system and chat without notes.

## 7. Core CS subjects

Short, clear answers are enough. Practise saying them aloud.

### Operating systems (Must)

**What to study**

- [ ] **Process vs thread:** Separate memory vs shared memory.
- [ ] **Context switch:** Saving one thread's state and loading another's.
- [ ] **Scheduling:** FCFS, SJF, Round Robin, Priority.
- [ ] **Virtual memory:** Pages, page faults, and thrashing.
- [ ] **Stack vs heap:** Automatic call memory vs requested memory.

**What to do**

- [ ] After LLD, use personal PDFs and GitHub Primer to review operating systems, databases and networking. Answer practice questions aloud.
- [ ] Operating systems — compare processes, threads, scheduling and virtual memory

**Interview questions**

- What happens in memory when you start a program?

**Enough when:** You can answer each point in under one minute.

### Concurrency (Must)

**What to study**

- [ ] **Race condition:** The result depends on timing.
- [ ] **Critical section:** Code that only one thread may run at a time.
- [ ] **Mutex vs semaphore:** One owner vs a limited number of users.
- [ ] **Deadlock conditions:** Mutual exclusion, hold and wait, no preemption, circular wait.
- [ ] **Prevention:** Take locks in the same order, use timeouts, hold locks briefly.
- [ ] **Concurrency vs parallelism:** Managing many tasks vs running them at the same moment.

**What to do**

- [ ] Concurrency — explain race conditions, locks and deadlocks with examples

**Interview questions**

- Write two threads that deadlock, then fix them.

**Enough when:** You can show a race condition in code and fix it.

### Networking (Must)

**What to study**

- [ ] **DNS:** Turns a name into an IP address, with caching.
- [ ] **TCP vs UDP:** Reliable and ordered vs fast with no guarantee.
- [ ] **TCP handshake:** SYN, SYN-ACK, ACK.
- [ ] **TLS:** Certificate check, key exchange, then encrypted data.
- [ ] **HTTP versions:** 1.1, 2 (many streams on one connection), 3 (over QUIC).
- [ ] **Cookies, sessions, tokens:** How a stateless protocol remembers a user.
- [ ] **OSI and TCP/IP layers:** Know the main layers and one protocol in each.

**What to do**

- [ ] Networking — trace a browser request through DNS, TCP, TLS and HTTP

**Interview questions**

- What happens when you type a URL and press Enter?

**Enough when:** You can answer the URL question in 2–3 minutes.

### OOP (Must)

**What to study**

- [ ] **Encapsulation:** Protect data behind methods.
- [ ] **Abstraction:** Show what it does, hide how.
- [ ] **Inheritance:** An "is a" relationship. Use it carefully.
- [ ] **Polymorphism:** Overloading (compile time) and overriding (run time).
- [ ] **Coupling and cohesion:** Aim for low coupling and high cohesion.

**What to do**

- [ ] OOP — explain encapsulation, abstraction, inheritance and polymorphism using toolkit code

**Interview questions**

- Abstraction vs encapsulation?

**Enough when:** You have a real code example for each one. Any project of yours works.

### Computer architecture (Basic)

**What to study**

- [ ] **Memory levels:** Registers, L1/L2/L3 cache, RAM, SSD, from fastest to slowest.
- [ ] **Locality:** Arrays are fast to scan because neighbours are loaded together.
- [ ] **CPU cores:** Why more threads than cores does not always help.

**What to do**

- [ ] Computer architecture — compare registers, CPU caches, RAM and disk

**Interview questions**

- Why is scanning an array faster than scanning a linked list?

**Enough when:** The three points above are enough.

### Mock interview (Must)

**What to study**

- [ ] **Answer shape:** Definition, small example, then where you used it.
- [ ] **Not knowing:** Say what you know, then how you would find the rest.

**What to do**

- [ ] Practice a mock CS interview using examples from the chat and cache projects

**Enough when:** Your answers use your own projects as examples.

## 8. Frontend basics

Only enough to build a page for your projects and answer simple questions. Go deeper after you get a job.

### Web basics (do this first) (Basic)

**What to study**

- [ ] **HTML and CSS:** Forms, semantic tags, flexbox, a simple responsive page.
- [ ] **JavaScript:** let/const, arrow functions, map/filter, async/await, fetch.
- [ ] **TypeScript:** Basic types, interfaces and optional fields. Angular uses it by default.
- [ ] **SPA and CORS:** Why the browser blocks a call to another origin, and how your API allows it.
- [ ] **Shared ideas:** Component, props or inputs, state, event, routing, API call. React, Angular and Blazor all have these.

**Interview questions**

- What is the difference between client-side and server-side rendering?

**Enough when:** You can call your API with fetch and show the result.

### React (Basic)

**What to study**

- [ ] **Components and JSX:** Functions that return UI.
- [ ] **Props vs state:** Data from the parent vs data the component owns.
- [ ] **useState:** Update state; never change it directly.
- [ ] **useEffect:** Run code after render; understand the dependency array.
- [ ] **Lists and keys:** Why each item needs a stable key.
- [ ] **Forms:** Controlled inputs.
- [ ] **Loading and error state:** Show both when you call an API.

**What to do**

- [ ] Connect a React page to the API

**Interview questions**

- What is the virtual DOM?
- What causes a component to render again?

**Enough when:** Login page, list page and one form. Skip Redux, Next.js and performance tuning for now.

### Angular (Basic)

**What to study**

- [ ] **Standalone components:** Class, template and styles together.
- [ ] **Data binding:** `{{ }}`, `[property]`, `(event)`, `[(ngModel)]`.
- [ ] **Services and DI:** Put API calls in a service. This is similar to DI in ASP.NET Core.
- [ ] **HttpClient and Observables:** subscribe, the async pipe, and a basic idea of RxJS.
- [ ] **Control flow:** @if and @for (older code uses `*ngIf` and `*ngFor`).
- [ ] **Routing:** Two pages and a link.
- [ ] **Signals:** Angular's newer way to hold state. Know the idea.

**What to do**

- [ ] Build the same view in Angular

**Interview questions**

- Angular vs React: what is the main difference? (Full framework vs UI library.)
- Observable vs Promise?

**Enough when:** The same list page works. Skip NgRx and advanced RxJS.

### Blazor (Basic)

**What to study**

- [ ] **What it is:** Web UI written in C# with Razor components.
- [ ] **Server vs WebAssembly:** Server runs over a SignalR connection; WebAssembly runs in the browser.
- [ ] **Parameters and events:** [Parameter] and EventCallback.
- [ ] **@bind:** Two-way binding for inputs.
- [ ] **Lifecycle:** OnInitializedAsync to load data.
- [ ] **HttpClient:** Call your API and show the result.

**What to do**

- [ ] Build a Blazor component that consumes the API

**Interview questions**

- When would a .NET team choose Blazor over React?

**Enough when:** One component that loads and shows data. Skip JavaScript interop and custom component libraries.

## 9. Project 1 · Real-time chat

Your main backend project. Build version 1 in C# only, then put it on your résumé.

### Project plan (Must)

**What to study**

- [ ] **What you are building:** A small Slack-style team chat: login, rooms, live messages, history, offline users, notifications.
- [ ] **What makes it good:** It keeps working when something fails: a client drops, a worker crashes, a message arrives twice.
- [ ] **Skills it proves:** API design, SQL, live connections, caching, messaging, testing, deployment.
- [ ] **Finish line for version 1:** Only C#, SignalR, PostgreSQL or SQL Server, Redis and RabbitMQ. Go comes later in the advanced stage.

**What to do**

- [ ] Write one page before coding: users, features, a simple diagram and what is out of scope

**Interview questions**

- Why did you build this, and what was the hardest part?

**Enough when:** Version 1 is live, has tests and a README, and is on your résumé. Don't wait for the advanced version.

### App design and layers (Must)

**What to study**

- [ ] **Message API:** Send, history, join room, mark as read.
- [ ] **Schema:** Users, rooms, members, messages; index on room and time.
- [ ] **Delivery guarantees:** At most once, at least once, and why exactly once is hard.
- [ ] **Message ordering:** Order inside one room using a server-side sequence or time.
- [ ] **Layers:** Domain, application, infrastructure.

**What to do**

- [ ] Define message APIs, delivery guarantees and a database schema for one shared app
- [ ] Split the C# API into domain, application and infrastructure layers

**Interview questions**

- How do you handle a user who was offline for an hour?

**Enough when:** You can draw the system and follow one message through it.

### WebSockets and SignalR (Must)

**What to study**

- [ ] **Polling, SSE, WebSocket:** Repeated requests, one-way stream, two-way connection.
- [ ] **SignalR:** Hubs, groups, automatic reconnect, transport fallback.
- [ ] **Heartbeat:** Ping to detect dead connections.
- [ ] **Presence:** Mark users offline after a missed heartbeat.
- [ ] **Slow clients:** A bounded queue, then drop or disconnect.
- [ ] **Scaling:** Users on different servers need a backplane such as Redis.

**What to do**

- [ ] Send admin notifications with SignalR
- [ ] Send live messages with SignalR, and load missed messages after a reconnect

**Interview questions**

- Why is it harder to scale WebSockets than normal HTTP?

**Enough when:** A client can reconnect and get the messages it missed.

### Redis (Must)

**What to study**

- [ ] **Data types:** String, hash, list, set, sorted set.
- [ ] **Uses:** Cache, session, rate limit, leaderboard, simple lock.
- [ ] **TTL and eviction:** Expiry, and policies such as allkeys-lru.
- [ ] **Cache-aside:** Read cache, then database, then fill the cache.
- [ ] **Pub/Sub:** Live messages only. Offline subscribers miss them.
- [ ] **Streams:** Like Pub/Sub, but stored and acknowledged.
- [ ] **Persistence:** RDB snapshot vs AOF log.
- [ ] **Cache stampede:** Many requests miss together. Use a lock or varied TTL.

**What to do**

- [ ] Cache user profiles in Redis and use it as the SignalR backplane for two API instances

**Interview questions**

- Why is Redis fast?
- How do you keep the cache and database in step?

**Enough when:** You know why Pub/Sub alone is not a reliable queue.

### RabbitMQ (Must)

**What to study**

- [ ] **Producer, queue, consumer:** The app that sends, the buffer, and the app that processes.
- [ ] **Exchange:** Producers send to an exchange, and it routes to queues.
- [ ] **Exchange types:** Direct (exact key), topic (pattern such as `order.*`), fanout (everyone), headers.
- [ ] **Binding and routing key:** The rule that connects an exchange to a queue.
- [ ] **Ack, nack, requeue:** A message is removed only after ack. Use manual ack after the work is done.
- [ ] **Prefetch:** Limits unacknowledged messages per consumer, so work is shared fairly.
- [ ] **Durable queue and persistent message:** You need both to survive a restart.
- [ ] **Publisher confirms:** The broker tells the producer that it has the message.
- [ ] **Competing consumers:** Several workers on one queue share the load.
- [ ] **Retry and backoff:** Retry temporary errors with a growing delay and a limit.
- [ ] **Dead-letter queue:** Where failed messages go after the last retry, for checking.
- [ ] **Idempotency:** The same message can arrive twice, so processing it twice must be safe. Store the message ID.
- [ ] **Ordering:** Several consumers or retries can break the order.

**What to do**

- [ ] Publish events to RabbitMQ and scale competing consumers
- [ ] Deduplicate deliveries and test retries and dead-letter routing

**Interview questions**

- What happens if a consumer crashes before it sends ack?
- How do you make sure a payment message is not processed twice?
- Your queue keeps growing. What do you check?

**Enough when:** You can kill a consumer during work and show that no message is lost or processed twice. Skip clustering and plugins; just know quorum queues are the replicated type.

### Logs, traces and resilience (Good)

**What to study**

- [ ] **Logs, metrics, traces:** What happened, how much, and where the time went.
- [ ] **Structured logs:** Searchable fields such as userId, not only text.
- [ ] **Correlation or trace ID:** Follow one request through all services.
- [ ] **OpenTelemetry:** Traces and spans from C# and Go.
- [ ] **Timeout, retry, circuit breaker:** Stop one slow service from breaking the others.
- [ ] **Health checks:** Liveness vs readiness.

**What to do**

- [ ] Add structured logs, error handling and OpenTelemetry traces

**Interview questions**

- A request is slow in production. How do you find out why?

**Enough when:** You can see one message's full path in a trace.

## 10. AI tools for developers

Use AI to work faster, and be able to prove that the code is right.

### Coding with AI assistants (Must)

**What to study**

- [ ] **Types of tools:** Autocomplete, chat, and agents that edit files and run tests. Examples: GitHub Copilot, Cursor, Claude Code.
- [ ] **Pick one:** Learn one tool well. The habits transfer to the others.
- [ ] **Give context:** Say the goal, the files, the rules, an example and how you will check it.
- [ ] **Plan first:** Ask for a plan, correct it, then let it write code in small steps.
- [ ] **Project instructions:** Keep a file in the repository with your build commands, style and rules, so the assistant follows them.
- [ ] **Good uses:** Tests, boilerplate, refactoring, explaining old code, debugging, documentation.
- [ ] **Weak uses:** Security decisions, unclear requirements, and code you can't explain.
- [ ] **Company data:** Never paste secrets, customer data or private code into a tool your employer has not approved.

**What to do**

- [ ] Build one feature with an AI agent: plan, small steps, tests, review

**Interview questions**

- How do you use AI in your daily work?
- Tell me about a time AI gave you wrong code. How did you notice?

**Enough when:** You have two real examples: one where AI saved time, and one where you caught its mistake.

### Reviewing AI-written code (Must)

**What to study**

- [ ] **Read every line:** You own the code you commit, whoever wrote it.
- [ ] **Common mistakes:** Methods or packages that don't exist, missing edge cases, old API versions, too much code.
- [ ] **Security check:** Injection, missing permission checks, secrets in code, unknown packages.
- [ ] **Performance check:** N+1 queries, missing paging, blocking calls inside async code.
- [ ] **Tests:** Write or check the expected results yourself, because AI can write tests that only confirm its own bug.

**What to do**

- [ ] Ask an assistant for an API endpoint, then list and fix every problem you find

**Interview questions**

- How do you check code that you did not write?

**Enough when:** You can review a 200-line change and find the real problems.

### Interviews with AI (Good)

**What to study**

- [ ] **Ask about the rules:** Some companies allow AI in a coding round and many ban it. Never use it secretly.
- [ ] **When it is allowed:** Explain your plan, check the output aloud, and test it.
- [ ] **When it is not allowed:** You still need DSA, SQL and C# without help, so practise without AI too.

**What to do**

- [ ] Do one mock with an AI assistant and one without

**Enough when:** You are comfortable in both formats.

## 11. Project 2 · AI support desk

A real backend product with AI inside it. This is what makes you more than a backend developer.

### Project plan (Must)

**What to study**

- [ ] **What you are building:** A support ticket system. Users ask questions, the AI answers from company documents with source links, and staff handle the rest.
- [ ] **Backend part:** Tickets, roles, file upload, background jobs, database, audit log.
- [ ] **AI part:** Search documents, answer with sources, suggest a reply, look up a ticket, ask a person before any change.
- [ ] **What makes it different:** A basic "chat with your PDF" app is very common. Yours has permissions, tests for answer quality, cost limits and failure handling.
- [ ] **Finish line:** Read-only answers with sources, an evaluation set, a live demo. Then add tools and MCP.

**What to do**

- [ ] Review target job descriptions and shortlist recurring skills
- [ ] Build the ticket API with roles, file upload and a background job

**Interview questions**

- Why does this need AI? What would you use without it?

**Enough when:** You can explain the problem, the design and one thing you would change.

### LLM basics in .NET (Must)

**What to study**

- [ ] **Tokens and context window:** How input size affects cost and limits.
- [ ] **Messages:** System, user and assistant messages; the model does not remember unless you send the history.
- [ ] **Temperature:** Lower gives more consistent answers.
- [ ] **Structured output:** Ask for JSON that matches a C# type, then validate it.
- [ ] **Streaming:** Show the answer as it is written.
- [ ] **Microsoft.Extensions.AI:** IChatClient gives one interface for many model providers.
- [ ] **Provider choice:** Azure OpenAI appears in many .NET job posts. A local model through Ollama lets you practise without paying per call.
- [ ] **Failure handling:** Timeout, retry on rate limits, fallback message, token limit per user.
- [ ] **Hallucination:** A confident but wrong answer. Reduce it with sources, and allow "I don't know".

**What to do**

- [ ] Add one AI endpoint: summarize a ticket and return typed JSON

**Interview questions**

- What is a token, and why does it matter for cost?
- The AI service is slow or down. What does your API do?

**Enough when:** You can call a model from ASP.NET Core with streaming, limits and error handling.

### RAG and vector search (Good)

**What to study**

- [ ] **Why RAG:** The model does not know your private documents, so you find the right text and send it with the question.
- [ ] **Embeddings:** Text turned into numbers so that similar meanings are close.
- [ ] **Chunking:** Split documents into useful pieces with a small overlap; keep the title and source.
- [ ] **Vector store:** pgvector keeps vectors in PostgreSQL. Azure AI Search is common in .NET jobs.
- [ ] **Hybrid search and reranking:** Combine keywords and meaning, then sort the best results again.
- [ ] **Permissions:** Filter by user access before search results reach the model.
- [ ] **Ingestion pipeline:** Upload, queue, read, chunk, embed, save. Use RabbitMQ and make it safe to run twice.
- [ ] **Updates:** Remove old chunks when a document changes.

**What to do**

- [ ] Build a read-only support agent over your project documentation
- [ ] Index documents and retrieve relevant passages with source links

**Interview questions**

- RAG vs fine-tuning?
- The answer is wrong. How do you find out if search or the model failed?

**Enough when:** Answers have correct source links, and users can't see documents they have no access to.

### Tools, agents and MCP (Good)

**What to study**

- [ ] **Tool calling:** The model asks for a function; your code decides whether to run it.
- [ ] **Agent:** A model that uses tools in a loop until the task is done. Set a step limit.
- [ ] **Workflow vs agent:** Use normal code when the steps are known. Use an agent only when they are not.
- [ ] **Microsoft Agent Framework:** Microsoft's successor to Semantic Kernel and AutoGen for agents in .NET.
- [ ] **Semantic Kernel:** Still named in many job posts, so know what it is.
- [ ] **MCP:** A standard way to give AI apps access to your tools and data. There is an official C# SDK.
- [ ] **Validation:** Check every tool argument as if a stranger sent it.

**What to do**

- [ ] Define typed tools for issue lookup and validate arguments
- [ ] Build a small MCP server in C# that lets an AI assistant search tickets with the user's permissions

**Interview questions**

- What is MCP, and how is it different from a normal REST API?
- When should you not use an agent?

**Enough when:** Your own coding assistant can search your tickets through your MCP server.

### AI safety (Good)

**What to study**

- [ ] **Prompt injection:** Text in a document or ticket can try to give the model orders.
- [ ] **Least privilege:** Read-only by default; the agent never has more access than the user.
- [ ] **Human approval:** A person confirms before anything is changed or sent.
- [ ] **Private data:** Remove personal data from prompts and logs where you can.
- [ ] **Limits:** Maximum steps, tokens and cost per user.

**What to do**

- [ ] Handle missing evidence and require approval before any write
- [ ] Test prompt injection, unauthorized calls and tool failures

**Interview questions**

- How do you stop an agent from doing something harmful?

**Enough when:** Your tests include an attack, and the system refuses it.

### Evaluate and deploy (Good)

**What to study**

- [ ] **Evaluation set:** 30–50 questions with expected answers and sources.
- [ ] **What to measure:** Correct source found, correct answer, p95 latency, cost per question.
- [ ] **AI as a judge:** A model can score answers, but check a sample yourself.
- [ ] **Regression:** Run the set again after every prompt or model change, like normal tests.
- [ ] **Traces:** Log each step, tool call and token count.

**What to do**

- [ ] Create an evaluation set and measure answer accuracy, latency and cost
- [ ] Deploy a demo with traces, usage limits and a reproducible README
- [ ] Add measured results to your résumé and portfolio

**Interview questions**

- How do you know your AI feature works?

**Enough when:** Your README has a results table, and shows one failure and how you fixed it.

## 12. Portfolio & résumé

Show two finished projects: the chat app and the AI support desk.

### Résumé (Must)

**What to study**

- [ ] **One page:** Skills, experience, projects, education, links.
- [ ] **Bullet formula:** What you did, how, and the result, with a number you can prove.
- [ ] **Chat project line:** Example: "Built a real-time chat with ASP.NET Core, SignalR, Redis and RabbitMQ; handled [N] connections at [X] ms p95 with no lost messages in failure tests."
- [ ] **AI project line:** Example: "Built an AI support desk in .NET with RAG and permission checks; [X]% correct on a [N]-question test set at [cost] per answer."
- [ ] **Real numbers only:** Replace every [ ] with a result you measured.
- [ ] **Keywords:** Use the words from the job description if they are true for you.
- [ ] **Defend every line:** Anything written there can become a question.

**What to do**

- [ ] Draft a one-page résumé with skills, experience and links
- [ ] Add a downloadable résumé and contact details

**Enough when:** You can talk for 2 minutes about every line.

### Portfolio and GitHub (Must)

**What to study**

- [ ] **README:** Problem, features, diagram, how to run, trade-offs, what you would improve.
- [ ] **Pinned projects:** Two or three finished ones are better than ten unfinished.
- [ ] **Clean repository:** No secrets, clear commits, tests that pass.
- [ ] **Demo:** A live link or a short video.

**What to do**

- [ ] Build a responsive portfolio with an introduction and project section
- [ ] Publish one Academy project with a screenshot and repository link
- [ ] Deploy the page and test links on mobile and desktop

**Interview questions**

- What was the hardest problem in this project?

**Enough when:** A stranger understands your project from the README in 2 minutes.

---

**WHILE YOU APPLY**

## 13. Job Hunt

Use real interviews to improve. Fix what each one shows you.

### Applications (Must)

**What to study**

- [ ] **Where to apply:** Company career pages, LinkedIn, Naukri and referrals.
- [ ] **Good match:** Apply when you meet about 60% of the requirements.
- [ ] **Tracker:** Company, role, date, stage, next action.
- [ ] **Read the results:** Few replies means fix the résumé; failed rounds show the topic to study.

**What to do**

- [ ] Apply to as many relevant companies as possible. Keep salary and company reputation flexible at the application stage.
- [ ] Track each company, role, application date, interview stage and next action.
- [ ] After each interview, record difficult questions and retry them before the next round.

**Enough when:** You apply every week and always know your next step.

### Technical, HR and STAR (Must)

**What to study**

- [ ] **Tell me about yourself:** 60–90 seconds: present, past projects, why this role.
- [ ] **Reason for switching:** Positive and honest: growth, better work. Don't criticise your employer.
- [ ] **Notice period and salary:** Know your numbers and your minimum before the call.
- [ ] **STAR:** Situation, Task, Action, Result. Spend most time on the Action.
- [ ] **Say "I":** Make your own part clear.

**What to do**

- [ ] Run a technical mock interview covering coding, system design and a C# project decision.
- [ ] Review HR expectations and rehearse answers about your background, reason for switching and career goals.
- [ ] Practice behavioral answers using STAR. Describe the Situation, your Task, the Action you took and the Result.
- [ ] Record a practice answer and check that it explains your own contribution and a concrete outcome.

**Interview questions**

- Why do you want to leave your current company?
- Where do you see yourself in 3 years?

**Enough when:** Every answer is under 2 minutes and ends with a result.

### Company culture (Must)

**What to study**

- [ ] **Research:** Product, values, recent news, and the interviewer's team.
- [ ] **Five stories:** Disagreement, change, ownership, mistake, hard deadline.
- [ ] **Fairness:** Explain the other person's view in the disagreement story.
- [ ] **Your questions:** Ask about the team, code review and what success looks like.

**What to do**

- [ ] Research the company’s values and match them to genuine examples from your experience.
- [ ] Prepare a teamwork story and explain how you resolved a disagreement.
- [ ] Describe a decision that demonstrates your work ethic and mindset.
- [ ] Explain how you adapted to a change and took ownership of the outcome.

**Interview questions**

- Tell me about a time you made a mistake.

**Enough when:** You have five real stories and three questions to ask.

## 14. Go fundamentals

A strong second language. Spend half your time on concurrency.

### Go basics (Good)

**What to study**

- [ ] **Modules and packages:** go mod init, imports; a capital letter makes a name public.
- [ ] **Slices vs arrays:** Length, capacity, append, and shared memory between slices.
- [ ] **Maps:** Check with value, ok; not safe for concurrent writes.
- [ ] **Structs and methods:** Value vs pointer receiver.
- [ ] **Interfaces:** Satisfied automatically. Keep them small.
- [ ] **Errors:** Return error, wrap with %w, check with errors.Is and errors.As.
- [ ] **defer:** Runs when the function ends. Use it to close things.
- [ ] **Generics:** Type parameters and constraints, basic use only.

**What to do**

- [ ] Create a module and a CLI with packages and error handling
- [ ] Use structs, interfaces and generics in a typed collection

**Interview questions**

- How is error handling in Go different from C# exceptions?
- Slice vs array?

**Enough when:** You can write a small CLI without copying code.

### HTTP service and tests (Good)

**What to study**

- [ ] **net/http:** Handler, ServeMux, middleware.
- [ ] **encoding/json:** Struct tags, decode and encode.
- [ ] **Table-driven tests:** The usual Go test style.
- [ ] **httptest:** Test handlers without a real server.

**What to do**

- [ ] Build a small HTTP service with JSON and tests

**Enough when:** A CRUD service with tests, using only the standard library.

### Go concurrency (Good)

**What to study**

- [ ] **Goroutine:** A light thread managed by the Go runtime.
- [ ] **Channels:** Unbuffered waits for the receiver; buffered waits only when full.
- [ ] **Closing channels:** The sender closes. Sending on a closed channel panics.
- [ ] **select:** Wait on several channels, or a timeout.
- [ ] **WaitGroup:** Wait for a group of goroutines to finish.
- [ ] **Mutex and RWMutex:** Protect shared state.
- [ ] **context:** Cancel work and set deadlines across calls.
- [ ] **Goroutine leak:** A goroutine that never stops. Know how each one ends.
- [ ] **Worker pool:** A fixed number of workers reading jobs from a channel.

**What to do**

- [ ] Coordinate goroutines with channels and WaitGroups
- [ ] Cancel a worker pool with context and deadlines
- [ ] Protect shared state with a mutex and run go test -race

**Interview questions**

- Goroutine vs OS thread?
- Channel or mutex: how do you choose?

**Enough when:** You can write a worker pool with cancellation from memory.

### Benchmarks and profiling (Basic)

**What to study**

- [ ] **testing.B:** Write and run a benchmark.
- [ ] **Allocations:** Read ns/op, B/op and allocs/op.
- [ ] **pprof:** Find the function that uses the most CPU.

**What to do**

- [ ] Benchmark a hot path and inspect a CPU profile

**Enough when:** You made one function faster and can show the numbers.

## 15. Real-time chat · Advanced

Version 2 of Project 1: Go, gRPC and harder distributed-system topics.

### Go gateway (Good)

**What to study**

- [ ] **Why Go here:** It handles many open connections with little memory. C# keeps the business rules.
- [ ] **Presence across servers:** Shared state in Redis with an expiry time.
- [ ] **Bounded queues:** Protect the server from slow clients.

**What to do**

- [ ] Implement JWT authentication in C# and token validation in Go
- [ ] Manage presence and bounded outbound queues with goroutines and channels
- [ ] Fan out live messages across two gateways with Redis Pub/Sub

**Interview questions**

- Why did you use two languages? What did it cost you?

**Enough when:** Two gateways run together and a user on one can talk to a user on the other.

### gRPC (Good)

**What to study**

- [ ] **Protocol Buffers:** Typed .proto contract with field numbers.
- [ ] **HTTP/2:** Small binary messages and streaming.
- [ ] **Four call types:** Unary, server stream, client stream, two-way stream.
- [ ] **Deadlines and status codes:** Always set a deadline.
- [ ] **Changing a contract:** Add fields; never reuse a field number.

**What to do**

- [ ] Connect the Go WebSocket gateway to C# over gRPC

**Interview questions**

- gRPC vs REST: when would you use each?

**Enough when:** Go calls C# with a deadline and handles an error.

### Outbox and saga (Good)

**What to study**

- [ ] **Dual-write problem:** Saving to the database and publishing are two steps, and one can fail.
- [ ] **Outbox:** Save the event in the same transaction, then publish it from a background worker.
- [ ] **Outbox still duplicates:** The worker can publish twice, so consumers must be idempotent.
- [ ] **Saga:** A long process made of local transactions.
- [ ] **Compensation:** An action that undoes an earlier step.
- [ ] **Choreography vs orchestration:** Services react to events, or one coordinator directs them.

**What to do**

- [ ] Save an outbox event in the same transaction as each message
- [ ] Implement a room creation saga that compensates for failed owner setup

**Interview questions**

- Why not use one transaction across all services?

**Enough when:** You can stop the broker, send a message, and see it published later.

### Kafka (Good)

**What to study**

- [ ] **Topic and partition:** A topic is a log split into partitions.
- [ ] **Offset:** A consumer's position. It can go back and replay.
- [ ] **Consumer group:** Each partition is read by one consumer in the group.
- [ ] **Key and order:** Same key goes to the same partition, so order is kept there.
- [ ] **Retention:** Messages stay for a set time, even after they are read.
- [ ] **Replication:** Copies on several brokers.

**What to do**

- [ ] Compare Kafka replay with RabbitMQ using a test event stream

**Interview questions**

- Kafka vs RabbitMQ: when do you choose each? (Event log and replay vs task routing.)

**Enough when:** Know the ideas and run one demo. Skip Kafka Streams, Connect and cluster setup.

### Run and load-test (Good)

**What to study**

- [ ] **Full stack in Compose:** API, gateway, database, Redis, RabbitMQ.
- [ ] **Load tool:** k6 or a similar tool.
- [ ] **p95 and p99:** Better than the average, because they show the slow users.
- [ ] **Failure test:** Stop one service and watch what happens.

**What to do**

- [ ] Run the stack in Docker and automate tests and deployment with GitHub Actions
- [ ] Load-test reconnects and worker failures and publish measured results

**Interview questions**

- How many users can your system handle, and what limits it?

**Enough when:** Your README shows real numbers and the first bottleneck.

## 16. Go cache

Small project, common interview question.

### LRU cache (Good)

**What to study**

- [ ] **Map + doubly linked list:** The map finds the item; the list keeps the order. Both are O(1).
- [ ] **Eviction:** Remove the item at the least recently used end.
- [ ] **Update on read:** Get moves the item to the front.
- [ ] **LRU vs LFU:** Least recently used vs least often used.

**What to do**

- [ ] Define Get, Set and Delete with tests for misses and updates
- [ ] Implement LRU eviction with a map and doubly linked list

**Interview questions**

- Why a doubly linked list and not a single one?

**Enough when:** You can write LRU in about 30 minutes, in Go or C#.

### TTL and safe access (Good)

**What to study**

- [ ] **Lazy vs active expiry:** Check on read, or clean in the background.
- [ ] **Test clock:** Control time in tests instead of sleeping.
- [ ] **Locking:** In LRU even Get changes the list, so a read lock is not enough.
- [ ] **Graceful shutdown:** Finish current requests, then stop.

**What to do**

- [ ] Add TTL with a test clock and background cleanup
- [ ] Synchronize reads and writes and run race tests
- [ ] Expose the cache over HTTP with graceful shutdown

**Enough when:** go test -race passes under heavy use.

### Cache strategy and results (Good)

**What to study**

- [ ] **Cache-aside, write-through, write-behind:** Who updates the cache, and when.
- [ ] **Invalidation:** Delete the key after the database is updated.
- [ ] **Hit ratio:** How often the cache answers.
- [ ] **When not to cache:** Data that changes often, or must always be exact.

**What to do**

- [ ] Benchmark hits, misses and concurrent workloads
- [ ] Try cache-aside for chat profiles and test invalidation after edits
- [ ] Document when to bypass the cache and publish benchmarks

**Interview questions**

- How do you handle stale data?

**Enough when:** You can explain your benchmark numbers.

## 17. C# desktop toolkit

Lowest priority for backend jobs. Useful for deeper C# practice.

### Desktop basics and MVVM (Later)

**What to study**

- [ ] **WPF and XAML:** Basic layout and controls.
- [ ] **Data binding:** INotifyPropertyChanged and ObservableCollection.
- [ ] **MVVM:** The view shows, the view model holds state, the model holds data.
- [ ] **Commands:** ICommand instead of click handlers.

**What to do**

- [ ] Create a desktop app with data binding
- [ ] Define a plugin interface and build an MVVM shell with dependency injection

**Enough when:** One working window with binding and a command.

### Plugins and reflection (Later)

**What to study**

- [ ] **Reflection:** Read types at run time and create objects. It is slower than normal calls.
- [ ] **Load assemblies:** Load a DLL and find the classes that implement your interface.
- [ ] **Trust:** A plugin runs with your app's rights, so load only trusted ones.
- [ ] **Delegates and events:** Progress callbacks, and unsubscribe on unload.
- [ ] **Failure isolation:** Catch plugin errors so the app keeps running.

**What to do**

- [ ] Use reflection to discover and load trusted plugin assemblies
- [ ] Pass delegates to plugins for progress callbacks
- [ ] Publish plugin lifecycle events and unsubscribe on unload
- [ ] Save settings and isolate plugin failures

**Interview questions**

- Where does ASP.NET Core use reflection?

**Enough when:** A new plugin DLL works without rebuilding the app.

### Threading in the toolkit (Later)

**What to study**

- [ ] **UI thread:** Only this thread may change controls; use Dispatcher to return to it.
- [ ] **Async files:** Keep the window responsive and support cancel.
- [ ] **Shared state:** lock, SemaphoreSlim, ConcurrentDictionary.

**What to do**

- [ ] Use async/await for file operations and support cancellation
- [ ] Run CPU work on a background thread and marshal UI updates
- [ ] Synchronize access to shared plugin state and test concurrent runs
- [ ] Ship a working plugin, automated tests and a demo in the portfolio

**Enough when:** The window never freezes, and cancel works.

---

**AFTER YOU GET A JOB**

## 18. Books

For after you get a job.

### The Pragmatic Programmer (Later)

**What to study**

- [ ] **DRY:** Keep each piece of knowledge in one place.
- [ ] **Orthogonality:** Change one part without breaking others.
- [ ] **Tracer bullets:** Build a thin working path through the system first.
- [ ] **Debugging:** Reproduce the problem before you fix it.

**What to do**

- [ ] The Pragmatic Programmer

**Enough when:** Pick one idea from each chapter and use it at work.
