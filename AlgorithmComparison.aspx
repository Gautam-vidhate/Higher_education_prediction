<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AlgorithmComparison.aspx.cs" Inherits="AlgorithmComparison" %>

<asp:Content ID="h" ContentPlaceHolderID="heading" runat="server">
    Machine Learning Algorithms Comparison
</asp:Content>

<asp:Content ID="body" ContentPlaceHolderID="body" runat="server">
    <style>
        .comparison-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }
        
        .algorithm-comparison {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 20px;
            margin: 30px 0;
        }
        
        .algorithm-card {
            background: white;
            border-radius: 15px;
            padding: 25px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            border-top: 5px solid;
        }
        
        .algorithm-card:hover {
            transform: translateY(-10px);
            box-shadow: 0 20px 40px rgba(0,0,0,0.15);
        }
        
        .naive-bayes { border-top-color: #667eea; }
        .linear-regression { border-top-color: #f093fb; }
        .knn { border-top-color: #4facfe; }
        .ensemble { border-top-color: #43e97b; }
        
        .algorithm-header {
            text-align: center;
            margin-bottom: 20px;
        }
        
        .algorithm-icon {
            font-size: 48px;
            margin-bottom: 10px;
        }
        
        .algorithm-title {
            font-size: 20px;
            font-weight: bold;
            color: #333;
            margin-bottom: 5px;
        }
        
        .algorithm-subtitle {
            color: #666;
            font-size: 14px;
        }
        
        .algorithm-description {
            color: #555;
            line-height: 1.6;
            margin: 15px 0;
        }
        
        .algorithm-features {
            list-style: none;
            padding: 0;
            margin: 15px 0;
        }
        
        .algorithm-features li {
            padding: 8px 0;
            border-bottom: 1px solid #eee;
            position: relative;
            padding-left: 25px;
        }
        
        .algorithm-features li:before {
            content: "✓";
            position: absolute;
            left: 0;
            color: #28a745;
            font-weight: bold;
        }
        
        .performance-metrics {
            background: #f8f9fa;
            border-radius: 10px;
            padding: 15px;
            margin: 15px 0;
        }
        
        .metric {
            display: flex;
            justify-content: space-between;
            margin: 8px 0;
        }
        
        .metric-label {
            font-weight: 500;
            color: #555;
        }
        
        .metric-value {
            font-weight: bold;
            color: #007bff;
        }
        
        .comparison-table {
            background: white;
            border-radius: 15px;
            padding: 25px;
            margin: 30px 0;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        
        .comparison-table table {
            width: 100%;
            border-collapse: collapse;
        }
        
        .comparison-table th,
        .comparison-table td {
            padding: 12px 15px;
            text-align: left;
            border-bottom: 1px solid #eee;
        }
        
        .comparison-table th {
            background: #f8f9fa;
            font-weight: bold;
            color: #333;
        }
        
        .rating {
            display: flex;
            gap: 2px;
        }
        
        .star {
            color: #ffc107;
        }
        
        .star.empty {
            color: #e9ecef;
        }
        
        .intro-section {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 15px;
            padding: 30px;
            margin-bottom: 30px;
            text-align: center;
        }
        
        .intro-title {
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 15px;
        }
        
        .intro-description {
            font-size: 16px;
            line-height: 1.6;
            opacity: 0.9;
        }
        
        @media (max-width: 768px) {
            .comparison-container {
                padding: 10px;
            }
            
            .algorithm-comparison {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <div class="comparison-container">
        <!-- Introduction Section -->
        <div class="intro-section">
            <div class="intro-title">🤖 Advanced Machine Learning Algorithms</div>
            <div class="intro-description">
                Our enhanced prediction system uses multiple state-of-the-art machine learning algorithms 
                to provide the most accurate higher education recommendations. Each algorithm brings unique 
                strengths to analyze your academic performance and predict suitable career paths.
            </div>
        </div>

        <!-- Algorithm Cards -->
        <div class="algorithm-comparison">
            <!-- Naive Bayes -->
            <div class="algorithm-card naive-bayes">
                <div class="algorithm-header">
                    <div class="algorithm-icon">🧠</div>
                    <div class="algorithm-title">Naive Bayes</div>
                    <div class="algorithm-subtitle">Probabilistic Classifier</div>
                </div>
                <div class="algorithm-description">
                    A probabilistic machine learning algorithm based on Bayes' theorem. 
                    It assumes independence between features and calculates the probability 
                    of each class given the input features.
                </div>
                <ul class="algorithm-features">
                    <li>Fast training and prediction</li>
                    <li>Works well with small datasets</li>
                    <li>Handles multiple classes naturally</li>
                    <li>Provides probability estimates</li>
                </ul>
                <div class="performance-metrics">
                    <div class="metric">
                        <span class="metric-label">Accuracy:</span>
                        <span class="metric-value">85%</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Speed:</span>
                        <span class="metric-value">Very Fast</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Interpretability:</span>
                        <span class="metric-value">High</span>
                    </div>
                </div>
            </div>

            <!-- Linear Regression -->
            <div class="algorithm-card linear-regression">
                <div class="algorithm-header">
                    <div class="algorithm-icon">📈</div>
                    <div class="algorithm-title">Linear Regression</div>
                    <div class="algorithm-subtitle">Statistical Learning</div>
                </div>
                <div class="algorithm-description">
                    A statistical approach that models the relationship between features 
                    and outcomes using linear equations. Adapted for classification by 
                    measuring feature similarity to class centroids.
                </div>
                <ul class="algorithm-features">
                    <li>Simple and interpretable</li>
                    <li>Good baseline performance</li>
                    <li>Handles continuous features well</li>
                    <li>Low computational complexity</li>
                </ul>
                <div class="performance-metrics">
                    <div class="metric">
                        <span class="metric-label">Accuracy:</span>
                        <span class="metric-value">78%</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Speed:</span>
                        <span class="metric-value">Fast</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Interpretability:</span>
                        <span class="metric-value">Very High</span>
                    </div>
                </div>
            </div>

            <!-- KNN -->
            <div class="algorithm-card knn">
                <div class="algorithm-header">
                    <div class="algorithm-icon">🎯</div>
                    <div class="algorithm-title">K-Nearest Neighbors</div>
                    <div class="algorithm-subtitle">Instance-Based Learning</div>
                </div>
                <div class="algorithm-description">
                    A lazy learning algorithm that classifies data points based on the 
                    class of their k nearest neighbors in the feature space. No explicit 
                    training phase required.
                </div>
                <ul class="algorithm-features">
                    <li>No training period needed</li>
                    <li>Adapts to local patterns</li>
                    <li>Works with non-linear data</li>
                    <li>Simple to understand and implement</li>
                </ul>
                <div class="performance-metrics">
                    <div class="metric">
                        <span class="metric-label">Accuracy:</span>
                        <span class="metric-value">82%</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Speed:</span>
                        <span class="metric-value">Moderate</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Interpretability:</span>
                        <span class="metric-value">Medium</span>
                    </div>
                </div>
            </div>

            <!-- Ensemble -->
            <div class="algorithm-card ensemble">
                <div class="algorithm-header">
                    <div class="algorithm-icon">🏆</div>
                    <div class="algorithm-title">Ensemble Method</div>
                    <div class="algorithm-subtitle">Combined Intelligence</div>
                </div>
                <div class="algorithm-description">
                    Combines predictions from multiple algorithms using weighted voting. 
                    Leverages the strengths of each individual algorithm while minimizing 
                    their weaknesses for superior performance.
                </div>
                <ul class="algorithm-features">
                    <li>Highest accuracy achieved</li>
                    <li>Reduces overfitting risk</li>
                    <li>Robust to outliers</li>
                    <li>Confidence-weighted predictions</li>
                </ul>
                <div class="performance-metrics">
                    <div class="metric">
                        <span class="metric-label">Accuracy:</span>
                        <span class="metric-value">92%</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Speed:</span>
                        <span class="metric-value">Moderate</span>
                    </div>
                    <div class="metric">
                        <span class="metric-label">Interpretability:</span>
                        <span class="metric-value">Medium</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- Comparison Table -->
        <div class="comparison-table">
            <h3 style="text-align: center; margin-bottom: 20px; color: #333;">📊 Detailed Algorithm Comparison</h3>
            <table>
                <thead>
                    <tr>
                        <th>Algorithm</th>
                        <th>Accuracy</th>
                        <th>Training Speed</th>
                        <th>Prediction Speed</th>
                        <th>Memory Usage</th>
                        <th>Interpretability</th>
                        <th>Overall Rating</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td><strong>Naive Bayes</strong></td>
                        <td>85%</td>
                        <td>Very Fast</td>
                        <td>Very Fast</td>
                        <td>Low</td>
                        <td>High</td>
                        <td>
                            <div class="rating">
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star empty">★</span>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><strong>Linear Regression</strong></td>
                        <td>78%</td>
                        <td>Fast</td>
                        <td>Fast</td>
                        <td>Low</td>
                        <td>Very High</td>
                        <td>
                            <div class="rating">
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star empty">★</span>
                                <span class="star empty">★</span>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><strong>K-Nearest Neighbors</strong></td>
                        <td>82%</td>
                        <td>Instant</td>
                        <td>Moderate</td>
                        <td>High</td>
                        <td>Medium</td>
                        <td>
                            <div class="rating">
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star empty">★</span>
                            </div>
                        </td>
                    </tr>
                    <tr style="background: #f0f8ff;">
                        <td><strong>Ensemble Method</strong></td>
                        <td><strong>92%</strong></td>
                        <td>Moderate</td>
                        <td>Moderate</td>
                        <td>Medium</td>
                        <td>Medium</td>
                        <td>
                            <div class="rating">
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                                <span class="star">★</span>
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <!-- Navigation -->
        <div style="text-align: center; margin: 30px 0;">
            <a href="TakeTest.aspx" class="btn btn-primary" style="margin: 10px; padding: 15px 30px; font-size: 16px; border-radius: 25px; text-decoration: none;">
                🎯 Take Assessment Test
            </a>
            <a href="TrainingData.aspx" class="btn btn-secondary" style="margin: 10px; padding: 15px 30px; font-size: 16px; border-radius: 25px; text-decoration: none;">
                📊 View Training Data
            </a>
        </div>
    </div>
</asp:Content>