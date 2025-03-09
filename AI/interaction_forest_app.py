import joblib
from numpy import ndarray
from flask import Flask, jsonify

app = Flask(__name__)

# Load the saved model
model = joblib.load("./random_forest_model(m3).joblib")

# Load the vectorizer used during training (if saved separately, else you need to redefine it)
vectorizer = joblib.load("./vectorizer.joblib")

# Function to interact with the model
def predict_career(skill_input):
    # Transform the skill input using the same vectorizer as during training
    skill_input_transformed = vectorizer.transform([skill_input])

    # Predict the career using the model
    prediction = model.predict(skill_input_transformed)

    # Return the prediction
    return prediction

@app.route('/<string:skills>')
def func(skills: str):
    skills = skills.replace('$', ' ')
    predicted_career: ndarray = predict_career(skills)
    return jsonify({'track': predicted_career.tolist()})

if __name__ == "__main__":
    app.run(debug=True)