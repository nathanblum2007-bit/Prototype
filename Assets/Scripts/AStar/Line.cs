using UnityEngine;

public struct Line {

    const float verticalLineSlope = 1e5f;

    float slope;
    float y_intercept;
    Vector2 pointOnLine_1;
    Vector2 pointOnLine_2;

    float slopePerpendicular;

    bool approachSide;

    public Line(Vector2 pointOnLine, Vector2 pointPerpendicularToLine){
        float dx = pointOnLine.x - pointPerpendicularToLine.x;
        float dy = pointOnLine.y - pointPerpendicularToLine.y;

        if(dx == 0){
            slopePerpendicular = verticalLineSlope;
        }else{
            slopePerpendicular = dy/dx;
        }
        
        if(slopePerpendicular == 0){
            slope = verticalLineSlope;
        }else{
            slope = -1 / slopePerpendicular;
        }
        
        y_intercept = pointOnLine.y - slope * pointOnLine.x;
        pointOnLine_1 = pointOnLine;
        pointOnLine_2 = pointOnLine + new Vector2(1, slope);

        approachSide = false;
        approachSide = GetSide(pointPerpendicularToLine);
    }

    bool GetSide(Vector2 p){
        return (p.x - pointOnLine_1.x) * (pointOnLine_2.y - pointOnLine_1.y) > (p.y - pointOnLine_1.y) * (pointOnLine_2.x - pointOnLine_1.x);
    }

    public bool HasCrossedLine(Vector2 p){
        return GetSide(p) != approachSide;
    }

    public float DistanceFromPoint(Vector2 p){
        float yInterceptPerpendicular = p.y - slopePerpendicular * p.x;
        float intersectX = (yInterceptPerpendicular - y_intercept) / (slope - slopePerpendicular);
        float intersectY = slope * intersectX + y_intercept;
        return Vector2.Distance(p, new Vector2(intersectX, intersectY));
    }

    public void DrawWithGizmos(float length){
        Vector3 lineDir = new Vector3(1, 0, slope).normalized;
        Vector3 lineCentre = new Vector3(pointOnLine_1.x, 0, pointOnLine_1.y) + Vector3.up;
        Gizmos.DrawLine(lineCentre - lineDir * length/2f, lineCentre + lineDir * length / 2f);
    }
}
