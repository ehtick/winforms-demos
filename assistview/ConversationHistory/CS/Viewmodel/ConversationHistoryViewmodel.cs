using Syncfusion.WinForms.AIAssistView;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using static AssistViewDemo.AIAssistViewModel;

namespace AssistViewDemo
{
#if NETCOREAPP
    [SupportedOSPlatform("windows")]
#endif
    /// <summary>
    /// View model for the Conversation History sample. Maintains a list of past
    /// conversations (each with a title, timestamp and stored messages) that the
    /// SfAIAssistView navigation pane displays, and a single active chat
    /// collection (<see cref="Chats"/>) bound to the control's Messages.
    /// </summary>
    internal class ConversationHistoryViewModel : INotifyPropertyChanged
    {
        private Author currentUser;
        public Author CurrentUser
        {
            get
            {
                return this.currentUser;
            }
            set
            {
                this.currentUser = value;
                RaisePropertyChanged("CurrentUser");
            }
        }

        // Author for the bot messages. The ContentTemplate is applied in
        // InitAI because the AIIcon property is set by XAML after the
        // constructor has already run and the conversations are built.
        private Author bot;

        private ObservableCollection<AssistConversationItem> conversations;
        public ObservableCollection<AssistConversationItem> Conversations
        {
            get { return this.conversations; }
            set
            {
                this.conversations = value;
                RaisePropertyChanged("Conversations");
            }
        }

        public ConversationHistoryViewModel()
        {
            this.CurrentUser = new Author { Name = "John" };

            var user = new Author { Name = "John" };
            // ContentTemplate is applied later (see InitAI) since AIIcon is
            // not yet assigned when the constructor runs.
            bot = new Author { Name = "Bot" };

            this.Conversations = new ObservableCollection<AssistConversationItem>()
            {
                new AssistConversationItem
                {
                    Title = "How to Improve Code Quality",
                    DateTime = DateTime.Now.AddMinutes(-30),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddMinutes(-30),
                            Text = "How to Improve Code Quality"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddMinutes(-29),
                            Text = "How to Improve Code Quality:\n\n" +
                                   "1. Follow SOLID principles (Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion) to create maintainable and scalable code.\n" +
                                   "2. Write comprehensive unit tests with high coverage to catch bugs early and facilitate refactoring with confidence.\n" +
                                   "3. Conduct regular code reviews to share knowledge, identify issues, and maintain consistent coding standards across the team.\n" +
                                   "4. Use static analysis tools like SonarQube or StyleCop to automatically detect code smells, security vulnerabilities, and potential bugs."
                        }
                    }
                },
                new AssistConversationItem
                {
                    Title = "Best Practices for API Design",
                    DateTime = DateTime.Now.AddDays(-1),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddDays(-1),
                            Text = "Best Practices for API Design"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddDays(-1).AddMinutes(1),
                            Text = "Best Practices for API Design:\n\n" +
                                   "1. Use RESTful principles with clear resource models and proper HTTP methods (GET for retrieval, POST for creation, PUT for updates, DELETE for removal).\n" +
                                   "2. Implement API versioning (URL-based or header-based) to maintain backward compatibility while introducing new features.\n" +
                                   "3. Provide comprehensive API documentation using tools like Swagger/OpenAPI with examples, error codes, and authentication details.\n" +
                                   "4. Design consistent error responses, implement rate limiting, and use proper status codes to communicate API behavior clearly."
                        }
                    }
                },
                new AssistConversationItem
                {
                    Title = "Cloud Migration Strategy",
                    DateTime = DateTime.Now.AddDays(-2),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddDays(-2),
                            Text = "Cloud Migration Strategy"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddDays(-2).AddMinutes(1),
                            Text = "Cloud Migration Strategy:\n\n" +
                                   "1. Assess current infrastructure by documenting applications, dependencies, performance metrics, and security requirements in detail.\n" +
                                   "2. Choose appropriate cloud services (IaaS, PaaS, SaaS) based on workload requirements, cost analysis, and organizational expertise.\n" +
                                   "3. Create a phased migration plan starting with non-critical systems, conducting thorough testing at each stage, and maintaining rollback procedures.\n" +
                                   "4. Monitor post-migration performance, optimize resource allocation, and continuously review costs to ensure ROI."
                        }
                    }
                },
                new AssistConversationItem
                {
                    Title = "Database Optimization Tips",
                    DateTime = DateTime.Now.AddDays(-3),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddDays(-3),
                            Text = "Database Optimization Tips"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddDays(-3).AddMinutes(1),
                            Text = "Database Optimization Tips:\n\n" +
                                   "1. Implement proper indexing on frequently queried columns, but avoid over-indexing which can slow down write operations.\n" +
                                   "2. Optimize queries by using EXPLAIN plans, eliminating N+1 queries, and using appropriate JOIN strategies for your database system.\n" +
                                   "3. Implement connection pooling to reuse database connections efficiently and reduce overhead from establishing new connections.\n" +
                                   "4. Use caching strategies (Redis, Memcached) for frequently accessed data, and consider database partitioning for very large datasets to improve query performance."
                        }
                    }
                },
                new AssistConversationItem
                {
                    Title = "Security Considerations",
                    DateTime = DateTime.Now.AddDays(-4),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddDays(-4),
                            Text = "Security Considerations"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddDays(-4).AddMinutes(1),
                            Text = "Security Considerations:\n\n" +
                                   "1. Implement robust authentication mechanisms (OAuth 2.0, JWT) and authorization frameworks (RBAC, ABAC) to control access to sensitive resources.\n" +
                                   "2. Encrypt sensitive data both in transit (TLS/SSL) and at rest using industry-standard encryption algorithms like AES-256.\n" +
                                   "3. Validate all user inputs on the server-side to prevent injection attacks, XSS, and other common vulnerabilities.\n" +
                                   "4. Conduct regular security audits, penetration testing, and stay updated with security patches to protect against emerging threats."
                        }
                    }
                },
                new AssistConversationItem
                {
                    Title = "Performance Tuning",
                    DateTime = DateTime.Now.AddDays(-5),
                    AssistItems = new ObservableCollection<object>
                    {
                        new TextMessage
                        {
                            Author = user,
                            DateTime = DateTime.Now.AddDays(-5),
                            Text = "Performance Tuning"
                        },
                        new TextMessage
                        {
                            Author = bot,
                            DateTime = DateTime.Now.AddDays(-5).AddMinutes(1),
                            Text = "Performance Tuning:\n\n" +
                                   "1. Profile your code using tools like dotTrace or profilers to identify bottlenecks and resource-intensive operations accurately.\n" +
                                   "2. Optimize algorithms by choosing appropriate data structures, reducing time complexity, and avoiding unnecessary computations.\n" +
                                   "3. Implement caching layers (distributed caches) and asynchronous processing to handle high loads and improve response times.\n" +
                                   "4. Use load balancing techniques and horizontal scaling to distribute traffic across multiple servers and ensure system reliability."
                        }
                    }
                }
            };
        }

        public void RaisePropertyChanged(string propName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
